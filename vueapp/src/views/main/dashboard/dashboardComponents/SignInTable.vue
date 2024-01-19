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
                    <tr v-for="(item,index) in displayedSignInData"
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

            <v-row>
                <v-col class="mt-3">
                    <v-pagination v-model="currentPage" :length="totalPages" @input="updatePage"></v-pagination>
                </v-col>
            </v-row>
        </v-card-text>
    </v-card>
</template>


<script setup lang="ts">
    import { ref, computed, onMounted } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { formatDateToString } from '@/utils/momentUtils';
    import { SignInNameForTableType } from '@/utils/conversionUtils';
    import { type LoginTodayModel } from '@/types/apiInterface';
    import { type MessageDialogConfig } from '@/types/vueInterface';


    const perPage = ref(8);
    const currentPage = ref(1); 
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

    const displayedSignInData = computed(() => {
        const start = (currentPage.value - 1) * perPage.value;
        const end = start + perPage.value;

        if (signInData.value) {
            return signInData.value.slice(start, end);
        }

        return [];
    });

    const totalPages = computed(() => {
        if (signInData.value) {
            return Math.ceil(signInData.value.length / perPage.value);
        }

        return 0;
    });

    const updatePage = (newPage: number) => {
        currentPage.value = newPage;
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
    .sample-table thead th:first-child {
        border-radius: 30px 0 0 30px
    }

    .sample-table thead th:last-child {
        border-radius: 0 30px 30px 0
    }

    th {
        background-color: #2469ce;
        color: #fff !important;
        height: 75px;
    }

    td {
        transition: all 0.3s ease-in-out;
        background-color: #ffffff;
        height: 50px;
    }

    tr {
        border-bottom: 1px solid #dddddd;
    }

        tr:last-of-type {
            border-bottom: 2px solid #009879;
        }

        tr:nth-of-type(even) td {
            background-color: #f6f6f6;
        }
</style>