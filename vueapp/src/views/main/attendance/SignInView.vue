<template>
    <BaseCard heading="系統登錄查詢">
        <v-card class="custom-outlined-card mb-10" variant="outlined">
            <v-container>
                <v-card-item>

                    <v-row>
                        <v-col cols="6">
                            <v-row>
                                <v-col cols="6">
                                    <div class="text-subtitle-2 font-weight-black mb-1">登綠日期(起)</div>
                                    <v-text-field v-model="signInDateS"
                                                  type="date"
                                                  density="compact"
                                                  variant="solo"
                                                  clearable>
                                    </v-text-field>
                                </v-col>
                                <v-col cols="6">
                                    <div class="text-subtitle-2 font-weight-black mb-1">時間</div>
                                    <v-text-field model-value="09:00:00"
                                                  type="time"
                                                  density="compact"
                                                  variant="solo"></v-text-field>
                                </v-col>
                            </v-row>
                        </v-col>
                        <v-col cols="6">
                            <v-row>
                                <v-col cols="6">
                                    <div class="text-subtitle-2 font-weight-black mb-1">登錄日期(迄)</div>
                                    <v-text-field v-model="signInDateE"
                                                  type="date"
                                                  density="compact"
                                                  variant="solo"
                                                  clearable>
                                    </v-text-field>
                                </v-col>
                                <v-col cols="6">
                                    <div class="text-subtitle-2 font-weight-black mb-1">時間</div>
                                    <v-text-field model-value="18:00:00"
                                                  type="time"
                                                  density="compact"
                                                  variant="solo"></v-text-field>
                                </v-col>
                            </v-row>
                        </v-col>
                    </v-row>
                    <v-row>
                        <v-col cols="3">
                            <div class="text-subtitle-2 font-weight-black mb-1">員工名字</div>
                            <v-select v-model="userInfoId"
                                      :items="userItems"
                                      item-title="text"
                                      item-value="value"
                                      density="compact"
                                      variant="solo">
                            </v-select>
                        </v-col>
                        <v-col cols="3">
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
                    <v-btn color="secondary"
                           @click="">
                        EXPORT
                    </v-btn>
                </v-card-action>
            </v-container>
        </v-card>


        <v-data-table :headers="signInHeaders" :items="signInData" class="elevation-1">
            <template v-slot:body="{ items }">
                <tr v-for="item in items" :key="item.raw.Id">
                    <td>{{item.raw.UserInfo.EnglishName}}</td>
                    <td>{{formatDateToString(item.raw.SignInDate,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    <td>
                        <v-chip class="ma-2"
                                :color="getLateStatusColor(item.raw.SignInDate)"
                                label>
                            {{getLateStatusText(item.raw.SignInDate)}}
                        </v-chip>
                    </td>
                    <td>{{calculateLateMinutes(item.raw.SignInDate)}}</td>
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

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const userInfoId = ref(0);
    const userItems = ref<SelectedOption[]>([]);
    const signInDateS = ref('');
    const signInDateE = ref('');
    const isLateDay = ref(false);
    const loading = ref(false);


    const signInHeaders = ref([
        { title: '人員', align: 'start', key: 'UserName', sortable: false },
        { title: '登錄時間', key: 'SignInDate' },
        { title: '遲到狀態', key: 'Status' },
        { title: '遲到時間', key: 'LateTime' },
    ]);
    const signInData = ref<SignIn[] | null>([]);
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });


    onMounted(async () => {
        await getUser();
        await searchItem();
    });

    const getUser = async () => {
        const url = '/api/Main/system/UserInfo/GetByUser';
        const param = { Id: userInfoId.value };

        try {
            const response: ApiResponse<UserInfo[]> = await get<UserInfo[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.EnglishName,
                        value: item.Id,
                    }));
                    userItems.value = [{ text: '全部', value: 0 }, ...options];
                }
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const searchItem = async () => {
        const url = '/api/Main/attendance/SignIn';
        const param: SignInQueryViewModel = {
            UserInfoId: userInfoId.value,
            SignInDateS: signInDateS.value,
            SignInDateE: signInDateE.value,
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

    const isLate = (signInDate: string): boolean => signInDate > '09:00:00';

    const getLateStatusText = (singInDate: string) => {
        singInDate = formatDateToString(singInDate,{pattern: 'HH:mm:ss'});
        return isLate(singInDate) ? '遲到' : '';
    };;

    const getLateStatusColor = (singInDate: string) => {
        singInDate = formatDateToString(singInDate,{pattern: 'HH:mm:ss'});
        return isLate(singInDate) ? 'red' : 'white';
    };

    const calculateLateMinutes = (signInDate: string) => {
        const signDate = new Date(signInDate);

        const lateTime = new Date(signDate);
        lateTime.setHours(9, 0, 0, 0);

        const timeDifference = signDate.getTime() - lateTime.getTime();
        const diffInMinutes = Math.floor(timeDifference / (1000 * 60));
        return diffInMinutes > 0 ? diffInMinutes + '分鐘' : '';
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