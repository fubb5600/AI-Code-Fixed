<template>
    <v-card class="calendar-card">
        <v-card-title>
            <h6 class="title text-h6 font-weight-black text-primary">最新公告</h6>
        </v-card-title>
        <v-card-text>
            <v-table class="sample-table mt-7">
                <thead>
                    <tr>
                        <th class="font-weight-medium text-subtitle-1" width="30%">公告日期</th>
                        <th class="font-weight-medium text-subtitle-1">主旨</th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="(item,index) in displayedAnnounceData"
                        :key="item.Id">
                        <td>{{formatDateToString(item.AnnounceDate,{ pattern: 'YYYY-MM-DD' }) }}</td>
                        <td>
                            <a href="#" @click="detailAnnouncePublish(item)">{{ item.Subject }}</a>
                        </td>
                    </tr>
                </tbody>
            </v-table>

            <v-row>
                <v-col>
                    <v-pagination v-model="currentPage" :length="totalPages" @input="updatePage"></v-pagination>
                </v-col>
            </v-row>
        </v-card-text>
    </v-card>


    <AnnouncePublishDetailDialog v-model="announcePublishDetailDialog.visible" @result="announcePublishDialogResult" :detail="announcePublishDetailDialog.detail" />
</template>


<script setup lang="ts">
    import { ref, computed, onMounted } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { formatDateToString } from '@/utils/momentUtils';
    import { SignInNameForTableType } from '@/utils/conversionUtils';
    import { type AnnouncePublish } from '@/types/apiInterface';
    import { type MessageDialogConfig, type AnnouncePublishDetailDialogConfig } from '@/types/vueInterface';
    import  AnnouncePublishDetailDialog from '@/components/main/dashboard/AnnouncePublishDetailDialog.vue';


    const perPage = ref(3); 
    const currentPage = ref(1); 
    const announcePublishData = ref<AnnouncePublish[] | null>([]);
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
    const announcePublishDetailDialog = ref<AnnouncePublishDetailDialogConfig>({
        visible: false,
        detail: null,
    });

    onMounted(async () => {
        await searchItem();
    });

    const searchItem = async () => {
        const url = '/api/Main/AnnouncePublish';

        try {
            const response: ApiResponse<AnnouncePublish[]> = await get<AnnouncePublish[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                announcePublishData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const detailAnnouncePublish = (publish: AnnouncePublish) => {
        announcePublishDetailDialog.value.detail = publish;
        announcePublishDetailDialog.value.visible = true;
    }

    const displayedAnnounceData = computed(() => {
        const start = (currentPage.value - 1) * perPage.value;
        const end = start + perPage.value;

        if (announcePublishData.value) {
            return announcePublishData.value.slice(start, end);
        }

        return [];
    });

    const totalPages = computed(() => {
        if (announcePublishData.value) {
            return Math.ceil(announcePublishData.value.length / perPage.value);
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