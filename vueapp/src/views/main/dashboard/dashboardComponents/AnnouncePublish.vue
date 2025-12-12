<template>
    <!-- 卡片容器填滿高度 + 四周內距 -->
    <v-card class="calendar-card d-flex flex-column fill-height pa-4">

        <!-- 標題區塊 -->
        <v-card-title class="py-2 px-4">
            <h6 class="title text-h6 font-weight-black text-primary">最新公告</h6>
        </v-card-title>

        <!-- 主要內容區塊撐滿 -->
        <v-card-text class="pa-0 d-flex flex-column flex-grow-1">

            <!-- 公告表格撐滿空間 -->
            <v-table class="sample-table flex-grow-1"
                     density="compact"
                     style="line-height: 1.6;">
                <thead>
                    <tr>
                        <th class="font-weight-medium text-subtitle-1" width="30%">公告日期</th>
                        <th class="font-weight-medium text-subtitle-1">主旨</th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="(item, index) in displayedAnnounceData" :key="item.Id">
                        <td>{{ formatDateToString(item.AnnounceDate, { pattern: 'YYYY-MM-DD' }) }}</td>
                        <td>
                            <a href="#"
                               @click="detailAnnouncePublish(item)"
                               class="text-body-2 d-inline-block text-truncate"
                               style="max-width: 100%; white-space: normal; line-height: 1.5;">
                                {{ item.Subject }}
                            </a>
                        </td>
                    </tr>
                </tbody>
            </v-table>

            <!-- 分頁區塊貼底 + 上邊框分隔 -->
            <v-row class="ma-0 pa-0 pt-2 pb-2 mt-auto" style="border-top: 1px solid #ccc;">
                <v-col class="text-center">
                    <v-pagination v-model="currentPage"
                                  :length="totalPages"
                                  @input="updatePage"
                                  density="comfortable"></v-pagination>
                </v-col>
            </v-row>
        </v-card-text>
    </v-card>

    <!-- 公告詳細 Dialog -->
    <AnnouncePublishDetailDialog v-model="announcePublishDetailDialog.visible"
                                 @result="announcePublishDialogResult"
                                 :detail="announcePublishDetailDialog.detail" />
</template>

<script setup lang="ts">
    import { ref, computed, onMounted } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { formatDateToString } from '@/utils/momentUtils';
    import { type AnnouncePublish } from '@/types/apiInterface';
    import { type MessageDialogConfig, type AnnouncePublishDetailDialogConfig } from '@/types/vueInterface';
    import AnnouncePublishDetailDialog from '@/components/main/dashboard/AnnouncePublishDetailDialog.vue';

    // 每頁顯示筆數
    const perPage = ref(5);

    // 目前頁碼
    const currentPage = ref(1);

    // 公告資料
    const announcePublishData = ref<AnnouncePublish[] | null>([]);

    // 錯誤對話框設定
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });

    // 公告詳細 Dialog 設定
    const announcePublishDetailDialog = ref<AnnouncePublishDetailDialogConfig>({
        visible: false,
        detail: null,
    });

    // 畫面掛載時取得資料
    onMounted(async () => {
        await searchItem();
    });

    // 呼叫 API 抓公告資料
    const searchItem = async () => {
        const url = '/api/Main/AnnouncePublish';
        try {
            const response: ApiResponse<AnnouncePublish[]> = await get<AnnouncePublish[]>(url);
            if (response.StatusCode === 200) {
                announcePublishData.value = response.Data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    // 打開公告詳細 Dialog
    const detailAnnouncePublish = (publish: AnnouncePublish) => {
        announcePublishDetailDialog.value.detail = publish;
        announcePublishDetailDialog.value.visible = true;
    };

    // 計算顯示中頁面資料
    const displayedAnnounceData = computed(() => {
        const start = (currentPage.value - 1) * perPage.value;
        const end = start + perPage.value;
        return announcePublishData.value ? announcePublishData.value.slice(start, end) : [];
    });

    // 計算總頁數
    const totalPages = computed(() => {
        return announcePublishData.value ? Math.ceil(announcePublishData.value.length / perPage.value) : 0;
    });

    // 切換頁面
    const updatePage = (newPage: number) => {
        currentPage.value = newPage;
    };

    // 開啟錯誤訊息 Dialog
    const openErrorDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '失敗';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-alert-circle-outline',
            color: 'error',
        };
    };
</script>
