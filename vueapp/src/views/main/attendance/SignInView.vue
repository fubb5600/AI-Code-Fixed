<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-card class="custom-outlined-card mb-10 py-5" variant="outlined">
                <v-card-item>
                    <v-row>
                        <div class="d-flex align-items-center">
                            <v-col cols="12">
                                <v-text-field v-model="userName"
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
                                    <SearchConditionCard v-model="searchCondition" @result="searchResult" />

                                </v-row>
                                <v-row>
                                    <v-checkbox class="font-weight-bold"
                                                v-model="isLateDay"
                                                color="secondary"
                                                hide-details
                                                label="遲到"></v-checkbox>
                                </v-row>
                            </v-card-item>
                        </div>
                    </v-expand-transition>
                </v-card-item>
            </v-card>

            
            <v-row justify="end">
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn prepend-icon="mdi-export-variant" color="secondary" @click="">
                        匯出
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn prepend-icon="mdi-plus" color="secondary" @click="addUser">
                        新增
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-else>
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiUser(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>

            <v-card class="custom-outlined-card mt-5" variant="outlined">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="signInData"
                              item-value="Id"
                              :sort-by="[{ key: 'SignInDate', order: 'desc' }]"
                              return-object
                              show-select>
                    <template v-slot:item.UserInfo.EnglishName="{ value }">
                        <td>{{ value }}</td>
                    </template>
                    <template v-slot:item.SignInDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>

        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type MessageDialogConfig } from '@/types/vueInterface';
    import { type UserInfo, type SignIn, type SignInQueryViewModel } from '@/types/apiInterface';
    import axios from 'axios';
    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import { formatDateToString } from '@/utils/momentUtils';
    import SearchConditionCard from '@/components/SearchConditionCard.vue'


    interface SelectedOption {
        text: string;
        value: number | null;
    }
    const show = ref(false);
    const signInData = ref<SignIn[] | null>([]);
    const isLateDay = ref(false);
    const loading = ref(false);
    const searchCondition = ref({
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
    const selected = ref([]);
    const headers = ref([
        { title: '人員', key: 'UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '登錄時間', key: 'SignInDate' }
    ]);

    onMounted(async () => {
        await searchItem();
    });

    const searchItem = async () => {
        const url = '/api/Main/SignIn';
        const param: SignInQueryViewModel = {
            DateS: searchCondition.value.sDateS,
            DateE: searchCondition.value.sDateE,
            UserInfoId: searchCondition.value.sUser,
            TimePeriod: searchCondition.value.sTimePeriord,
            isLateDay: isLateDay.value
        };

        loading.value = true;

        try {
            const response: ApiResponse<SignIn[]> = await get<SignIn[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                signInData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const searchResult = async (condition: any) => {
        if (condition) {
            searchCondition.value = condition;
        }
    };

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

<style scoped>
    .custom-outlined-card {
        border: 1px dashed #EAEAEA;
        border-radius: 10px !important;
        box-shadow: none !important;
        background-color: #f8f9fa;
    }
</style>