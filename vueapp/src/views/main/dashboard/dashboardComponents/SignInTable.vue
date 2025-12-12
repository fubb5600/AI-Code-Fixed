<template>
  <!-- 外層結構：v-app -> v-main（確保滿版高度） -->
  <v-app>
    <v-main class="main-wrapper">
      <v-container fluid class="full-container">
        <!-- 員工出缺勤卡片 -->
          <v-card class="calendar-card pa-4 fill-height">
              <v-card-title class="d-flex justify-space-between align-center">
                  <h6 class="text-h6 font-weight-black text-primary">員工出缺勤表</h6>
                  <div class="d-flex align-center">
                      <v-icon class="me-1 text-grey-darken-1" icon="mdi-calendar-week" size="x-small" />
                      <span class="text-body-1 text-grey-darken-1">{{ formattedToday() }}</span>
                  </div>
              </v-card-title>

              <!-- 表格內容 -->
              <v-card-text class="pa-0 d-flex flex-column flex-grow-1">
                  <div class="table-wrapper">
                      <v-table class="sample-table" density="comfortable">
                          <thead>
                              <tr>
                                  <th class="font-weight-medium text-subtitle-1">人員</th>
                                  <th class="font-weight-medium text-subtitle-1">狀態</th>
                                  <th class="font-weight-medium text-subtitle-1">登錄時間</th>
                              </tr>
                          </thead>
                          <tbody>
                              <tr v-for="(item, index) in displayedSignInData" :key="item.EnglishName">
                                  <td>{{ item.EnglishName }}</td>
                                  <td v-if="item.SignInStatusTypeId > 0">
                                      <v-chip :color="getStatusColor(item.SignInStatusTypeId)" label>
                                          {{ SignInNameForTableType(item.SignInStatusTypeId.toString())[0] }}
                                      </v-chip>
                                  </td>
                                  <td v-else></td>
                                  <td>
                                      {{ formatDateToString(item.SignInDate, { pattern: 'YYYY-MM-DD HH:mm:ss' }) }}
                                  </td>
                              </tr>
                          </tbody>
                      </v-table>
                  </div>

                  <!-- 分頁控制（如有多頁） -->
                  <div v-if="totalPages > 1" class="pagination-wrapper text-center">
                      <v-pagination v-model="currentPage"
                                    :length="totalPages"
                                    @input="updatePage"></v-pagination>
                  </div>
              </v-card-text>
          </v-card>
      </v-container>
    </v-main>
  </v-app>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue';
import { get, type ApiResponse } from '@/services/api';
import { formatDateToString } from '@/utils/momentUtils';
import { SignInNameForTableType } from '@/utils/conversionUtils';
import { type LoginTodayModel } from '@/types/apiInterface';
import { type MessageDialogConfig } from '@/types/vueInterface';

/* 資料處理 */
const perPage = ref(15);
const currentPage = ref(1);
const signInData = ref<LoginTodayModel[] | null>([]);

const messageDialog = ref<MessageDialogConfig>({
  visible: false,
  title: '',
  message: '',
  iconConfig: null,
});

/** 初始載入 */
onMounted(async () => {
  await searchItem();
});

/** 呼叫 API 取得資料 */
const searchItem = async () => {
  const url = '/api/Main/SignIn/GetByLoginToday';
  try {
    const response: ApiResponse<LoginTodayModel[]> = await get<LoginTodayModel[]>(url);
    if (response.StatusCode === 200) {
      signInData.value = response.Data || [];
      currentPage.value = 1;
    } else {
      openErrorDialog(response.Message);
    }
  } catch (error: any) {
    openErrorDialog(error.message);
  }
};

/** 狀態顏色 */
const getStatusColor = (statusId: number) => {
  const colorInfo = SignInNameForTableType(statusId.toString());
  return colorInfo[1];
};

/** 顯示今天日期 */
const formattedToday = () => {
  const today = new Date();
  const year = today.getFullYear();
  const month = (today.getMonth() + 1).toString().padStart(2, '0');
  const day = today.getDate().toString().padStart(2, '0');
  const weekday = today.getDay();
  const weekdays = ['週日', '週一', '週二', '週三', '週四', '週五', '週六'];
  return `${year}-${month}-${day} (${weekdays[weekday]})`;
};

/** 顯示目前頁面資料 */
const displayedSignInData = computed(() => {
  const start = (currentPage.value - 1) * perPage.value;
  const end = start + perPage.value;
  return signInData.value ? signInData.value.slice(start, end) : [];
});

/** 計算總頁數 */
const totalPages = computed(() => {
  return signInData.value ? Math.ceil(signInData.value.length / perPage.value) : 0;
});

/** 換頁 */
const updatePage = (newPage: number) => {
  currentPage.value = newPage;
};

/** 錯誤訊息 */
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

<style scoped>
/* 強制畫面撐滿高度 */
    .main-wrapper {
        min-height: 100%;
        max-height: 100%;
        background-color: #f7f9fc;
    }

/* 外層容器設定 */
    .full-container {
        width: 100% !important;
        height: 100% !important;
        padding: 0 !important;
        margin: 0 !important;
        display: flex;
        justify-content: center;
        align-items: flex-start;
    }

/* 卡片設定 */
.calendar-card {
  width: 100%;
  max-width: 1200px;
  flex: 1;
  display: flex;
  flex-direction: column;
  margin-bottom: 0;
  background-color: white;
  box-shadow: none;
}

/* 表格寬度限制 */
.table-wrapper {
   width: 100%;
  margin: 0 auto;
  padding-bottom: 0;
}

/* 表格樣式微調 */
    .sample-table {
        margin-bottom: 0 !important;
    
        --v-table-row-bottom-border-width: 0;
    }
.calendar-card {
  height: 100%;

}
/* 分頁區調整 */
.pagination-wrapper {
  margin-top: 4px;
  margin-bottom: 0 !important;
  padding-bottom: 0 !important;
  line-height: 1;
}
</style>
