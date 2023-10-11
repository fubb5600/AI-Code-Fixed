<template>
    <v-card flat class="w-100 h-100" >
        <v-card-text>
            <div class="d-flex align-center">
                <div>
                    <h5 class="title text-h5 font-weight-black">員工出缺勤表</h5>
                </div>
                <v-divider  class="border-opacity-75 ms-4" :thickness="4" inset vertical></v-divider>
                <h6 class="text-h6 text-grey-darken-1 ms-4">
                    Today
                </h6>
            </div>

            <v-table class="month-table mt-7">
                <template v-slot:default>
                    <thead>
                        <tr>
                            <th class="font-weight-medium text-subtitle-1">人員</th>
                            <th class="font-weight-medium text-subtitle-1">狀態</th>
                            <th class="font-weight-medium text-subtitle-1">登錄時間</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="item in signInData"
                            :key="item.EnglishName"
                            :class="item.activestate"
                            class="month-item">
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                        </tr>
                    </tbody>
                </template>
            </v-table>
        </v-card-text>
    </v-card>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import axios from 'axios';
    import { get, type ApiResponse } from '@/services/api';
    import { formatDateToString } from '@/utils/momentUtils';
    import { type SignIn, type SignInQueryViewModel } from '@/types/apiInterface';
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
        const url = '/api/Main/attendance/GetByLoginToday';      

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