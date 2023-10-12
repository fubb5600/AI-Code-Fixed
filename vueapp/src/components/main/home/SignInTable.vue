<template>
    <v-card flat class="w-100 h-100">
        <v-card-text>
            <div class="d-flex align-center">
                <div>
                    <h5 class="title text-h5 font-weight-black">員工出缺勤表</h5>
                </div>
                <v-divider class="border-opacity-75 ms-4" :thickness="4" inset vertical></v-divider>
                <h6 class="text-h6 text-grey-darken-1 ms-4">
                    Today
                </h6>
            </div>

            <v-table class="mt-7 align-center">
                <template v-slot:default>
                    <thead>
                        <tr>
                            <th class="font-weight-medium text-subtitle-1">人員</th>
                            <th class="font-weight-medium text-subtitle-1">狀態</th>
                            <th class="font-weight-medium text-subtitle-1">登錄時間</th>
                        </tr>
                    </thead>
                    <tbody >
                        <tr v-for="item in signInData"
                            :key="item.EnglishName">
                            <td><h3 class="font-weight-medium">{{item.UserInfo.EnglishName}}</h3></td>
                            <td>
                                <v-chip class="ma-2"
                                        :color="getStatusColor(item.SignInStatusTypeId)"
                                        label>{{SignInNameForTableType(item.SignInStatusTypeId.toString())[0]}}</v-chip>
                            </td>
                            <td>
                                <h4 class="font-weight-medium">
                                    {{formatDateToString(item.SignInDate,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}
                                </h4>
                            </td>
                        </tr>
                    </tbody>
                </template>
            </v-table>
        </v-card-text>
    </v-card>

    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import axios from 'axios';
    import { get, type ApiResponse } from '@/services/api';
    import { formatDateToString } from '@/utils/momentUtils';
    import { SignInNameForTableType } from '@/utils/conversionUtils';
    import { type SignIn } from '@/types/apiInterface';
    import { type MessageDialogConfig } from '@/types/vueInterface';
    import MessageDialog from '@/components/MessageDialog.vue';


    const signInData = ref<SignIn[] | null>([]);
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
        const url = '/api/Main/attendance/SignIn/GetByLoginToday';

        try {
            const response: ApiResponse<SignIn[]> = await get<SignIn[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                signInData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const getStatusColor = (statusId: number) => {
        const colorInfo = SignInNameForTableType(statusId.toString());
        return colorInfo[1]; // 获取颜色值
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