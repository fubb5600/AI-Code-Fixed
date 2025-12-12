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
                                    <SearchCard v-model="searchCard" @result="searchResult" />
                                </v-row>
                            </v-card-item>
                        </div>
                    </v-expand-transition>
                </v-card-item>
            </v-card>

            <v-row justify="end">
                <v-col cols="auto">
                    <v-btn v-permission="[17]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                        匯出
                    </v-btn>
                </v-col>
                <v-col cols="auto">
                    <v-btn v-permission="[67]" prepend-icon="mdi-plus" color="secondary" @click="addAnnualLeaveDays">
                        新增特休天數
                    </v-btn>
                </v-col>
            </v-row>

            <div>
                <v-tabs v-model="tab" color="secondary" align-tabs="start" stacked class="mt-8">
                    <v-tab :value="1">特休請休狀況</v-tab>
                    <v-tab :value="2">未請休結算狀況</v-tab>
                    <v-tab :value="3" v-permission="[67]">特休管理(管理者)</v-tab>
                </v-tabs>
                <v-window v-model="tab">
                    <v-window-item :value="1">
                        <v-container fluid>
                            <AnnualLeaveCard :data="annualData" @select="selectedResult" @result="commonResult" />
                        </v-container>
                    </v-window-item>
                    <v-window-item :value="2">
                        <v-container fluid>
                            <UnAnnualLeaveCard :data="unAnnualData" />
                        </v-container>
                    </v-window-item>
                    <v-window-item :value="3">
                        <v-container fluid>
                            <AnnualLeaveMasterCard :data="annualMasterData" @select="selectedResult" @delete="deleteResult" @result="annualMasterResult" @switchToTab="handleSwitchToTab" />
                        </v-container>
                    </v-window-item>
                </v-window>
            </div>
        </v-card-item>


        <AnnualLeaveEditDialog v-model="annualLeaveEditDialog.visible" @result="annualLeaveDialogResult" :add="annualLeaveEditDialog.add" :annual="annualLeaveEditDialog.annual" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { useStore } from 'vuex';
    import { get, type ApiResponse } from '@/services/api';
    import { type AnnualLeaveEditDialogConfig ,type MessageDialogConfig } from '@/types/vueInterface';
    import { type TakeLeave, type AnnualLeaveViewModel, type AnnualLeaveDaysViewModel } from '@/types/apiInterface';


    import BaseCard from '@/components/BaseCard.vue';
    import SearchCard from '@/components/SearchCard.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import AnnualLeaveCard from '@/views/main/attendance/annualLeaveTabsComponents/AnnualLeaveCard.vue';
    import UnAnnualLeaveCard from '@/views/main/attendance/annualLeaveTabsComponents/UnAnnualLeaveCard.vue';
    import AnnualLeaveMasterCard from '@/views/main/attendance/annualLeaveTabsComponents/AnnualLeaveMasterCard.vue';
    import SalaryEditDialog from '@/components/main/attendance/SalaryEditDialog.vue';
    import AnnualLeaveEditDialog from '@/components/main/attendance/AnnualLeaveEditDialog.vue';

    const store = useStore();
    const tab = ref(null);
    const show = ref(false);
    const actionMode = ref('');
    const keywords = ref('');
    const isMaster = ref(false);
    const annualData = ref<TakeLeave[] | null>([]);
    const unAnnualData = ref<AnnualLeaveViewModel[] | null>([]);
    const annualMasterData = ref<AnnualLeaveViewModel[] | null>([]);
    const defaultData = ref<AnnualLeaveDaysViewModel>({
        Id: 0,
        SettlementDateS: '',
        SettlementDateE:'',
        AnnualLeaveDays: 0,
        Memo: '',
        Status: true,
        UserInfoId: 0
    });
    const annualLeaveEditDialog = ref<AnnualLeaveEditDialogConfig>({
        visible: false,
        add: null,
        annual: null,
    });
    const searchCard = ref({
        sDateS: '',
        sDateE: '',
        sUser: 0,
        sTimePeriord: '',
    });
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
    
    onMounted(async () => {
        await searchItem();
        await searchNotUsedItem();

        //有「特休管理(管理者)」權限再載入資料
        const auths = store.state.Auth.filter(i => i === 67)
        if (auths.length !== 0) {
            await searchAnnualLeaveMaster();
        }
    });


    const searchItem = async () => {
        const url = '/api/Main/TakeLeave';
        const param = {
            DateS: searchCard.value.sDateS,
            DateE: searchCard.value.sDateE,
            UserInfoId: searchCard.value.sUser,
            TimePeriod: searchCard.value.sTimePeriord,
            TakeLeaveTypeId: 1,

            KeyWords: keywords.value
        };

        try {
            const response: ApiResponse<TakeLeaveResponse> = await get<TakeLeaveResponse>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data.Data;
                annualData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const searchNotUsedItem = async () => {
        const url = '/api/Main/AnnualLeave';
        const param: AnnualLeaveViewModel = {
            UserInfoId: searchCard.value.sUser,
        };

    try {
        const response: ApiResponse<AnnualLeaveViewModel[]> = await get<AnnualLeaveViewModel[]>(url, param);
        if (response.StatusCode === 200) {
            const data = response.Data;
            if (isMaster.value) {
                unAnnualData.value = data || [];
            }
            else {
                unAnnualData.value = data || [];
                //annualMasterData.value = data || [];
            }           
        } else {
            openErrorDialog(response.Message);
        }
    } catch (error: any) {
        openErrorDialog(error.message);
    }
    };

    const searchAnnualLeaveMaster = async () => {
        const url = '/api/Main/AnnualLeave/GetAnnualLeaveMaster';
        const param: AnnualLeaveViewModel = {
            UserInfoId: searchCard.value.sUser
        };

        try {
            const response: ApiResponse<AnnualLeaveViewModel[]> = await get<AnnualLeaveViewModel[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                annualMasterData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

   
    const addAnnualLeaveDays = () => {
        actionMode.value = '新增';
        annualLeaveEditDialog.value.add = Object.assign({}, defaultData.value);
        annualLeaveEditDialog.value.annual = annualMasterData.value?.map(obj => {
            return { id: obj.UserInfoId, day: obj.AnnualLeaveDays } as any
        });
        annualLeaveEditDialog.value.visible = true;
    };

    const annualMasterResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchNotUsedItem();
            await searchItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const annualLeaveDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchNotUsedItem();
            await searchItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const handleSwitchToTab = async (Id: number) => {
        searchCard.value.sUser = Id;
        isMaster.value = true;
        await searchItem();
        await searchNotUsedItem();
        tab.value = 1 as any;
    };

    const searchResult = async (condition: any) => {
        if (condition) {
            searchCard.value = condition;
        }
    };

    const openSuccessDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '成功';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-check-circle-outline',
            color: 'success',
        };
    }

    const openErrorDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '失敗';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-alert-circle-outline',
            color: 'error',
        };
    }
</script>
