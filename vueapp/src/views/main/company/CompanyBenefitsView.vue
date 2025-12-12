<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-row>
                <v-col cols="3">
                    <div class="font-weight-bold">申請日期(起)</div>
                    <v-text-field v-model="DateS"
                                  type="date"
                                  density="compact"
                                  variant="outlined"
                                  clearable>
                    </v-text-field>
                </v-col>
                <v-col cols="3">
                    <div class="font-weight-bold">申請日期(迄)</div>
                    <v-text-field v-model="DateE"
                                  type="date"
                                  density="compact"
                                  variant="outlined"
                                  clearable>
                    </v-text-field>
                </v-col>
            </v-row>
            <div class="d-flex align-center gap-2 mt-5">
                <v-btn prepend-icon="mdi-magnify" color="primary" @click="searchItem" :loading="loading">
                    查詢
                </v-btn>
                <v-btn v-permission="[35]" prepend-icon="mdi-plus" color="secondary" @click="addCompanyBenefits">
                    收入
                </v-btn>
                <v-btn v-permission="[35]" prepend-icon="mdi-minus" color="secondary" @click="addExpense">
                    支出
                </v-btn>
                <v-btn v-permission="[38]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                    匯出
                </v-btn>

                <v-spacer></v-spacer>
                <div v-if="selected.length > 0">
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[37]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiCompanyBenefits(selected)">
                        刪除
                    </v-btn>
                </div>
            </div>

            <v-card class="custom-outlined-card mt-8">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="processedData"
                              item-value="Month"
                              :sort-by="[{ key: 'Month', order: 'asc' }]"
                              return-object
                              show-select>
                    <template v-slot:item.Action="{ item }">
                        <v-icon v-permission="[36]" color="primary" class="me-2" @click="viewDetails(item.Month)">mdi-eye</v-icon>
                        <v-icon v-permission="[36]" color="primary" class="me-2" @click="editMonth(item.Month)">mdi-lead-pencil</v-icon>
                        <v-icon v-permission="[37]" color="primary" class="me-2" @click="deleteMonth(item.Month)">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>

        <CompanyBenefitsDetailDialog v-model="companyBenefitsDetailDialog.visible" :detail="companyBenefitsDetailDialog.detail" />
        <BenefitsPreviewDialog v-model="benefitsPreviewDialog.visible" :date="benefitsPreviewDialog.date" />
        <DirectAddFormDialog v-model="directAddFormDialog.visible" @result="directAddFormDialogResult" @addToTable="handleDirectAdd" :add="directAddFormDialog.add" :edit="directAddFormDialog.edit" :accountBalance="totalBalance" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>

<script setup lang="ts">
    import { ref, onMounted, computed } from 'vue';
    import { get, del, post, type ApiResponse } from '@/services/api';
    import { type CompanyBenefits, type CompanyBenefitsQueryViewModel, type CompanyBenefitsStatisticsViewModel, type DeleteViewModel, type FeeApply } from '@/types/apiInterface';
    import { type CompanyBenefitsEditDialogConfig, type CompanyBenefitsDetailDialogConfig, type CompanyBenefitsFormDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import CompanyBenefitsDetailDialog from '@/components/main/company/CompanyBenefitsDetailDialog.vue';
    import BenefitsPreviewDialog from '@/components/main/company/BenefitsPreviewDialog.vue';
    import DirectAddFormDialog from '@/components/main/company/components/DirectAddFormDialog.vue';

    const actionMode = ref('');
    const loading = ref(false);
    const DateS = ref('');
    const DateE = ref('');
    const selected = ref<CompanyBenefits[]>([]);
    const companyBenefitsData = ref<CompanyBenefits[] | null>([]);

    // ✅ 新增：期初餘額（DateS 前一日以前的淨額）
    const openingBalance = ref(0);

    const defaultData = ref<CompanyBenefits>({
        Id: 0,
        Type: '',
        IEDate: '',
        ReceiptNumber: '',
        ProductName: '',
        ProductType: '',
        Price: 0,
        Memo: '',
        UserInfoId: 0
    });

    const headers = ref([
        // ✅ 顯示名稱改為「日期」，鍵仍用 Month（避免大改欄位/slot）
        { title: '日期', key: 'Month' },
        { title: '支出金額', key: 'ExpenseAmount' },
        { title: '收入金額', key: 'IncomeAmount' },
        { title: '餘額', key: 'Balance' },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);

    // 工具：計算一批交易的淨額（收入-支出） ✅
    const calcNet = (items: CompanyBenefits[]) =>
        items.reduce((sum, it) => sum + (it.Type === 'Income' ? it.Price : (it.ProductName === '支出' ? -it.Price : 0)), 0);

    // 计算总余额（保留你原本的計算，用於 Dialog 傳值）
    const totalBalance = computed(() => {
        if (!companyBenefitsData.value || companyBenefitsData.value.length === 0) {
            return 0;
        }
        let totalIncome = 0;
        let totalExpense = 0;
        companyBenefitsData.value.forEach(item => {
            if (item.Type === 'Income') totalIncome += item.Price;
            else if (item.Type === 'Expense') totalExpense += item.Price;
        });
        return totalIncome - totalExpense;
    });

    // ✅ 依「日期」彙總並計算逐日「累計餘額」
    const processedData = computed(() => {
        if (!companyBenefitsData.value || companyBenefitsData.value.length === 0) {
            return [];
        }

        // 1) 先把區間內資料依「YYYY-MM-DD」彙總
        const dailyData: Record<string, { incomeAmount: number; expenseAmount: number }> = {};
        companyBenefitsData.value.forEach(item => {
            const day = formatDateToString(item.IEDate, { pattern: 'YYYY-MM-DD' });
            if (!dailyData[day]) dailyData[day] = { incomeAmount: 0, expenseAmount: 0 };
            if (item.Type === 'Income') dailyData[day].incomeAmount += item.Price;
            else if (item.ProductName === '支出') dailyData[day].expenseAmount += item.Price;
        });

        // 2) 依日期由小到大排序
        const days = Object.keys(dailyData).sort((a, b) => a.localeCompare(b));

        // 3) 從「期初餘額」開始逐日累加
        let running = openingBalance.value;
        const rows = [];
        for (const day of days) {
            const inc = dailyData[day].incomeAmount;
            const exp = dailyData[day].expenseAmount;
            running += inc - exp; // 累計餘額
            rows.push({
                Month: day,              // 保持鍵名，表頭顯示成「日期」
                IncomeAmount: inc,
                ExpenseAmount: exp,
                Balance: running         // ✅ 逐日累計餘額（不再是每列都相同）
            });
        }
        return rows;
    });

    const companyBenefitsDetailDialog = ref<CompanyBenefitsDetailDialogConfig>({
        visible: false,
        detail: null
    });

    const benefitsPreviewDialog = ref<{ visible: boolean, date: string }>({
        visible: false,
        date: ''
    });

    const directAddFormDialog = ref<CompanyBenefitsFormDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });

    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });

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
        const url = '/api/Main/CompanyBenefits';

        loading.value = true;
        try {
            // 1) 區間內資料
            const param: CompanyBenefitsQueryViewModel = {
                DateS: DateS.value,
                DateE: DateE.value,
                IEDate: ''
            };
            const response: ApiResponse<CompanyBenefits[]> = await get<CompanyBenefits[]>(url, param);
            if (response.StatusCode === 200) {
                companyBenefitsData.value = (response.Data || []).map(it => ({
                    ...it,
                    Type: it.Type === '收入' ? 'Income' : it.Type === '支出' ? 'Expense' : it.Type
                }));
            } else {
                openErrorDialog(response.Message);
                companyBenefitsData.value = [];
            }

            // 不合併 FeeApply 至 CompanyBenefits，避免同日重複統計

            // 2) ✅ 期初餘額：如果有起始日，抓「起始日前一天」為止的所有交易，計算收入-支出
            if (DateS.value) {
                const d = new Date(DateS.value);
                d.setDate(d.getDate() - 1);
                const dayBefore = d.toISOString().slice(0, 10);

                const paramBefore: CompanyBenefitsQueryViewModel = {
                    DateS: '',
                    DateE: dayBefore,
                    IEDate: ''
                };
                const respBefore: ApiResponse<CompanyBenefits[]> = await get<CompanyBenefits[]>(url, paramBefore);
                if (respBefore.StatusCode === 200) {
                    openingBalance.value = calcNet(respBefore.Data || []);
                } else {
                    openingBalance.value = 0;
                }
            } else {
                // 沒有選起始日 → 期初當 0（只看區間內累計）
                openingBalance.value = 0;
            }
        } catch (error: any) {
            openingBalance.value = 0;
            companyBenefitsData.value = [];
            openErrorDialog(error.message);
        }
        loading.value = false;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/CompanyBenefits';
        const data: DeleteViewModel = { Id };
        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
                await searchItem();
            }
            else {
                openErrorDialog(`${actionMode.value}失敗！`);
            }
        }
        catch (error: any) {
            openErrorDialog(error.Message);
        }
    };

    const addCompanyBenefits = () => {
        actionMode.value = '新增';
        directAddFormDialog.value.add = {
            ...defaultData.value,
            Type: 'Income',
            ProductName: '收入',
            ProductType: '收入'
        };
        directAddFormDialog.value.visible = true;
    };

    //支出
    const addExpense = () => {
        actionMode.value = '新增';
        directAddFormDialog.value.add = {
            ...defaultData.value,
            Type: 'Expense',
            ProductName: '支出',
            ProductType: '支出'
        };
        directAddFormDialog.value.visible = true;
    };

    // 直接新增收入至表格
    const addDirectIncome = () => {
        actionMode.value = '新增';
        directAddFormDialog.value.add = {
            ...defaultData.value,
            Type: 'Income',
            ProductName: '收入',
            ProductType: '收入'
        };
        directAddFormDialog.value.visible = true;
    };

    // 直接新增支出至表格
    const addDirectExpense = () => {
        actionMode.value = '新增';
        directAddFormDialog.value.add = {
            ...defaultData.value,
            Type: 'Expense',
            ProductName: '支出',
            ProductType: '支出'
        };
        directAddFormDialog.value.visible = true;
    };

    // 處理直接新增到表格的項目
    const handleDirectAdd = async (item: CompanyBenefits) => {
        if (!companyBenefitsData.value) companyBenefitsData.value = [];
        companyBenefitsData.value.unshift(item);
        openSuccessDialog(`直接新增${item.Type === 'Income' ? '收入' : '支出'}成功！`);
    };

    const directAddFormDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        } else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const editCompanyBenefits = (company: CompanyBenefits) => {
        actionMode.value = '更新';
        directAddFormDialog.value.edit = company;
        directAddFormDialog.value.visible = true;
    };

    const deleteCompanyBenefits = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiCompanyBenefits = (selectedItems: CompanyBenefits[]) => {
        if (selectedItems.length > 0) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = selectedItems.map(i => i.Id);
            deleteDialog.value.visible = true;
        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) deleteData(Id);
    };

    // 檢視指定日期的明細
    const viewDetails = (month: string) => {
        const monthData = (companyBenefitsData.value || []).filter(item =>
            formatDateToString(item.IEDate, { pattern: 'YYYY-MM-DD' }) === month
        );

        const income = monthData
            .filter(i => i.Type === 'Income')
            .reduce((sum, i) => sum + i.Price, 0);
        const expense = monthData
            .filter(i => i.Type === 'Expense')
            .reduce((sum, i) => sum + i.Price, 0);

        const detail: CompanyBenefitsStatisticsViewModel = {
            MonthYear: month,
            Income: income,
            Expense: expense,
            Balance: income - expense,
            CompanyBenefits: monthData
        };

        companyBenefitsDetailDialog.value.detail = detail;
        companyBenefitsDetailDialog.value.visible = true;
    };

    const openBenefitsPreview = (month: string) => {
        benefitsPreviewDialog.value.date = month;
        benefitsPreviewDialog.value.visible = true;
    };

    const editMonth = (month: string) => {
        actionMode.value = '編輯月份';
        // 視需要補上你的編輯流程
    };

    const deleteMonth = (month: string) => {
        const monthItems = companyBenefitsData.value?.filter(item =>
            formatDateToString(item.IEDate, { pattern: 'YYYY-MM-DD' }) === month
        );
        if (monthItems && monthItems.length > 0) {
            actionMode.value = '刪除月份';
            deleteDialog.value.Id = monthItems.map(item => item.Id);
            deleteDialog.value.visible = true;
        }
    };

    const openSuccessDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '成功';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = { material: 'mdi-check-circle-outline', color: 'success' };
    }

    const openErrorDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '失敗';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = { material: 'mdi-alert-circle-outline', color: 'error' };
    }
</script>
