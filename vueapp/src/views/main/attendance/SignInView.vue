<template>
    <BaseCard heading="系統登錄管理">
        <v-card class="custom-outlined-card mb-10" variant="outlined">
            <v-container>
                <v-card-item>
                    <v-row>
                        <SearchConditionCard v-model="searchCondition" @result="searchResult" />

                        <v-col cols="4">
                            <v-checkbox class="mt-5"
                                        v-model="isLateDay"
                                        label="遲到"></v-checkbox>
                        </v-col>
                    </v-row>
                </v-card-item>
                <v-card-action class="d-flex gap-2 justify-center">
                    <v-btn prepend-icon="mdi-magnify"
                           color="primary"
                           @click="searchItem">
                        SEARCH
                    </v-btn>
                    <v-btn color="accent"
                           @click="">
                        EXPORT
                    </v-btn>
                </v-card-action>
            </v-container>
        </v-card>


        <v-data-table :headers="signInHeaders" :items="signInData" class="elevation-1"
                      :sort-by="[{ key: 'SignInDate', order: 'desc' }]">
            <template v-slot:body="{ items }">
                <tr v-for="item in items" :key="item.raw.Id">
                    <td>{{item.raw.UserInfo.EnglishName}}</td>
                    <td>{{formatDateToString(item.raw.SignInDate,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                </tr>
            </template>
        </v-data-table>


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

    const signInData = ref<SignIn[] | null>([]);
    const isLateDay = ref(false);
    const loading = ref(false);
    const searchCondition = ref({
        sDateS: '',
        sDateE: '',
        sUser: 0,
        sTimePeriord: '',
    });
    const signInHeaders = ref([
        { title: '人員', align: 'start', key: 'UserName', sortable: false },
        { title: '登錄時間', key: 'SignInDate' }
    ]);    
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
    

    onMounted(async () => {
        await searchItem();
    });

    const searchItem = async () => {
        const url = '/api/Main/attendance/SignIn';
        const param: SignInQueryViewModel = {
            DateS: searchCondition.value.sDateS,
            DateE: searchCondition.value.sDateE,
            UserInfoId: searchCondition.value.sUser,
            TimePeriod: searchCondition.value.sTimePeriord,
            isLateDay:isLateDay.value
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
        border: #ffff;
        border-radius: 10px !important;
        box-shadow: none !important;
        background-color: #f8f9fa;
    }
</style>