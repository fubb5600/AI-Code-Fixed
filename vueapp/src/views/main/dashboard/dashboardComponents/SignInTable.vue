<template>
    <v-card class="calendar-card">
        <v-card-title>
            <h6 class="title text-h6 font-weight-black text-primary">員工出缺勤表</h6>
            <v-icon class="me-3 text-grey-darken-1" icon="mdi-calendar-week" size="x-small"></v-icon>
            <span class="text-body-1 text-grey-darken-1"> {{ formattedToday() }}</span>
        </v-card-title>
        <v-card-text>
            <v-table class="sample-table">
                <thead>
                    <tr>
                        <th class="font-weight-medium text-subtitle-1">人員</th>
                        <th class="font-weight-medium text-subtitle-1">狀態</th>
                        <th class="font-weight-medium text-subtitle-1">登錄時間</th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="(item,index) in signInData"
                        :key="item.EnglishName">
                        <td>{{ item.EnglishName }}</td>
                        <td v-if="item.SignInStatusTypeId > 0">
                            <v-chip :color="getStatusColor(item.SignInStatusTypeId)" label>
                                {{SignInNameForTableType(item.SignInStatusTypeId.toString())[0]}}
                            </v-chip>
                        </td>
                        <td v-else></td>
                        <td>{{formatDateToString(item.SignInDate,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </tr>
                </tbody>
            </v-table>
        </v-card-text>
    </v-card>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { formatDateToString } from '@/utils/momentUtils';
    import { SignInNameForTableType } from '@/utils/conversionUtils';
    import { type LoginTodayModel } from '@/types/apiInterface';
    import { type MessageDialogConfig } from '@/types/vueInterface';

   
    const signInData = ref<LoginTodayModel[] | null>([]);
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
        const url = '/api/Main/SignIn/GetByLoginToday';

        try {
            const response: ApiResponse<LoginTodayModel[]> = await get<LoginTodayModel[]>(url);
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

    const formattedToday = () => {
        const today = new Date();
        const year = today.getFullYear();
        const month = (today.getMonth() + 1).toString().padStart(2, '0'); 
        const day = today.getDate().toString().padStart(2, '0');
        const weekday = today.getDay();

        const weekdays = ['週日', '週一', '週二', '週三', '週四', '週五', '週六'];
        const formattedWeekday = weekdays[weekday];

        return `${year}-${month}-${day} (${formattedWeekday})`;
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


<style scoped>
    .sample-table {
        border-collapse: collapse;
    }

        .sample-table th {
            background-color: #3b7ddd;
            color: #fff;
            width: 5vw;
            height: 45px !important;
            border: 1px solid #dee2e6;
            position: sticky;
            top: 0;
            z-index: 2;
        }

        .sample-table td {
            background-color: #f8f9fa;
            transition: all 0.3s ease-in-out;
            width: 5vw;
            height: 45px !important;
            border: 1px solid #dee2e6;
            font-size: 15px;
        }

        .sample-table tr:hover td {
            background-color: #e9ecef;
            transition: all 0.3s ease-in-out;
        }

        .sample-table tr td:first-child {
            border-left: 5px solid #3b7ddd;
            transition: all 0.3s ease-in-out;
        }

        .sample-table tr:hover td:first-child {
            border-left: 5px solid #669ae5;
            transition: all 0.3s ease-in-out;
        }

    .v-table .v-table__wrapper > table > thead > tr > th {
        color: #fff !important;
    }

    .sample-table thead th:first-child {
        border-radius: .95rem 0 0 0;
        border: 1px solid #dee2e6;
    }

    .sample-table thead th:last-child {
        border-radius: 0 .95rem 0 0;
        border-right: 1px solid #dee2e6;
    }

    .sample-table tbody tr:last-child td:first-child {
        border-radius: 0 0 0 .95rem;
        border-right: 1px solid #dee2e6;
    }

    .sample-table tbody tr:last-child td:last-child {
        border-radius: 0 0 .95rem 0;
        border: 1px solid #dee2e6;
    }
</style>