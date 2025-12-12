<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-card class="custom-outlined-card mb-10 py-5" variant="outlined">
                <v-card-item>
                    <v-row>
                        <div class="d-flex align-items-center">
                            <v-col cols="12">
                                <v-text-field class="ml-4"
                                              v-model="keywords"
                                              label="關鍵字查詢"
                                              variant="outlined"
                                              density="compact"
                                              single-line
                                              hide-details
                                              prepend-inner-icon="mdi-magnify"
                                              color="secondary">
                                </v-text-field>
                            </v-col>
                            <v-col>
                                <v-btn color="primary" @click="searchItem">查詢</v-btn>
                            </v-col>
                            <v-col>
                                <v-btn variant="text" @click="show = !show">進階查詢</v-btn>
                            </v-col>
                        </div>
                    </v-row>

                    <v-expand-transition>
                        <div v-show="show">
                            <v-divider class="mt-10" style="border-top: 1px dashed #000;"></v-divider>

                            <v-card-item class="mt-5">
                                <v-row>
                                    <SearchCard v-model="searchCard" @result="searchResult" param="search" />
                                </v-row>
                            </v-card-item>
                        </div>
                    </v-expand-transition>
                </v-card-item>
            </v-card>

            <v-row justify="end">
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn v-permission="[22]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                        匯出
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn v-permission="[19]" prepend-icon="mdi-plus" color="secondary" @click="addSignInTime">
                        新增
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-else>
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[21]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiSignInTime(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>
            <div>
                <v-tabs v-model="tab" color="secondary" align-tabs="start" stacked class="mt-8">
                    <v-tab :value="1">登入申請</v-tab>
                    <v-tab :value="2" v-permission="[68]">登入管理(管理者)</v-tab>
                    <v-tab :value="3" v-permission="[69]">統計表</v-tab>
                </v-tabs>
                <v-window v-model="tab">
                    <v-window-item :value="1">
                        <v-container fluid>
                            <SignInCard :data="signInData" @delete="deleteResult" @select="selectedMasterResult" @result="commonResult" param="card" />
                        </v-container>
                    </v-window-item>
                    <v-window-item :value="2">
                        <v-container fluid>
                            <SignInMasterCard :data="signInViewModelData" @select="selectedResult" @delete="deleteResult" @result="signInDialogResult" @switchToTab="handleSwitchToTab" param="master" />
                        </v-container>
                    </v-window-item>
                    <v-window-item :value="3">
                        <v-container fluid>
                            <StatisticsCard />
                        </v-container>
                    </v-window-item>
                </v-window>
            </div>
        </v-card-item>


        <SignInEditDialog v-model="signInEditDialog.visible" @result="signInDialogResult" :add="signInEditDialog.add" :edit="signInEditDialog.edit" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>

<script setup lang="ts">
    import { useStore } from 'vuex';
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type SignInAddDialogConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { type SignIn, type SignInQueryViewModel, type SignInViewModel, type SignInStatisticsViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import BaseCard from "@/components/BaseCard.vue";
    import SearchCard from '@/components/SearchCard.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import SignInMasterCard from '@/views/main/field/fieldTabsComponents/SignInMasterCard.vue';
    import SignInCard from '@/views/main/field/fieldTabsComponents/SignInCard.vue';
    import StatisticsCard from '@/views/main/field/fieldTabsComponents/StatisticsCard.vue';
    import SignInEditDialog from '@/components/main/field/SignInEditDialog.vue';

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const store = useStore();

    const tab = ref<number | null>(null);
    const show = ref(false);
    const actionMode = ref('');
    const keywords = ref('');
    const selected = ref([]);

    const unitItems = ref<SelectedOption[]>([]);
    const signInData = ref<SignIn[] | null>([]);
    const signInViewModelData = ref<SignInStatisticsViewModel[] | null>([]);
    
    const defaultData = ref<SignInViewModel>({
        Id: 0,
        SignInDate: '',
        TimeStart: '',
        TimeEnd: '',
        Memo: ''
    });
    
    const searchCard = ref({
        sDateS: '',
        sDateE: '',
        sUser: 0,
        sTimePeriord: '',
    });
    
    const signInEditDialog = ref<SignInAddDialogConfig>({
        visible: false,
        add: null,
        edit: null,
    });
    
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
    
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });

    // Event handlers
    const searchResult = ref<((val: any) => any) | undefined>(undefined);
    const deleteResult = ref<((val: any) => any) | undefined>(undefined);
    const selectedMasterResult = ref<((val: any) => any) | undefined>(undefined);
    const commonResult = ref<((val: any) => any) | undefined>(undefined);
    const selectedResult = ref<((val: any) => any) | undefined>(undefined);
    const signInDialogResult = ref<((val: any) => any) | undefined>(undefined);
    const deleteDialogResult = ref<((val: number[]) => any) | undefined>(undefined);

    const param: SignInQueryViewModel = {
        DateS: '',
        DateE: '',
        UserInfoId: 0,
        TimePeriod: '',
        KeyWords: '',
        isLateDay: false
    };

    const searchItem = async () => {
        // Implementation for searchItem
    };

    const handleSwitchToTab = async (tabId: number) => {
        tab.value = tabId;
    };

    const addSignInTime = () => {
        signInEditDialog.value = {
            visible: true,
            add: defaultData.value,
            edit: null,
        };
    };

    const deleteMultiSignInTime = async (selected: number[]) => {
        const url = '/api/Main/SignIn';
        const param: DeleteViewModel = {
            Id: selected
        };

        try {
            const response: ApiResponse<null> = await del<null>(url, param);
            if (response.StatusCode === 200) {
                await searchItem();
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };
</script>