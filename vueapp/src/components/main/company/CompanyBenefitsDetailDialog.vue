<template>
    <v-dialog v-model="dialogVisible" max-width="1200px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <v-container>
                    <div class="mb-4">
                        <div class="font-weight-bold mb-2">收入（CompanyBenefits）</div>
                        <v-data-table :headers="headers"
                                      :items="incomeItems">
                            <template v-slot:item.IEDate="{ value }">
                                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
                            </template>
                            <template v-slot:item.Type="{ value }">
                                <td>
                                    <v-chip :style="{ backgroundColor: value === 'Income' ? '#153d77' : '#F06445' }" color="white" label>
                                        {{ displayNameForBenefitsType(value) }}
                                    </v-chip>
                                </td>
                            </template>
                            <template v-slot:no-data></template>
                        </v-data-table>
                    </div>

                    <div>
                        <div class="font-weight-bold mb-2">支出（FeeApply）</div>
                        <div class="mb-2">當日福利金支出筆數：{{ expenseCount }}，總額：{{ expenseTotal }}</div>
                        <FeeApplyTable :data="feeApplyItems" func="" />
                    </div>
                </v-container>
            </v-card-text>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref,watch, computed } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type CompanyBenefits, type CompanyBenefitsStatisticsViewModel, type FeeApply } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForBenefitsType } from '@/utils/conversionUtils';
    import FeeApplyTable from '@/components/main/fee/FeeApplyTable.vue';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        detail: {
            type: Object as () => CompanyBenefitsStatisticsViewModel | null,
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean]
    }>();


    const formTitle = ref('');
    const dialogVisible = ref(false);
    const IEDDate = ref('');
    const incomeTitleDate = ref('');
    const companyBenefitsData = ref<CompanyBenefits[] | null>([]);
    const incomeItems = ref<CompanyBenefits[] | null>([]);
    const feeApplyItems = ref<FeeApply[] | null>([]);
    const headers = ref([
        { title: '項目', key: 'ProductName', align: 'start', sortable: false },
        { title: '金額', key: 'Price' },
        { title: '日期', key: 'IEDate' }
    ]);


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.detail, async (newVal) => {
        if (newVal) {
            formTitle.value = '檢視帳目';
            IEDDate.value = newVal.MonthYear;
            const all = (newVal.CompanyBenefits || []).map(it => ({
                ...it,
                Type: it.Type === '收入' ? 'Income' : it.Type === '支出' ? 'Expense' : it.Type
            }));
            companyBenefitsData.value = all;
            const incomes = all.filter(i => i.Type === 'Income' || i.ProductName === '收入');
            incomeItems.value = incomes;
            if (incomes.length > 0 && incomes[0].IEDate) {
                incomeTitleDate.value = formatDateToString(incomes[0].IEDate, { pattern: 'MM-DD' });
            } else if (newVal.MonthYear) {
                const fallback = `${newVal.MonthYear}-01`;
                incomeTitleDate.value = formatDateToString(fallback, { pattern: 'MM-DD' });
            } else {
                incomeTitleDate.value = '';
            }

            // 載入當月支出（FeeApply），僅依月份過濾，類別不限
            await loadFeeApplyByMonth(IEDDate.value);
        }
    });

    const loadFeeApplyByMonth = async (monthStr: string) => {
        const urlApproved = '/api/Main/FeeApply';
        const urlUnApproved = '/api/Main/FeeApply/GetUnApproval1';

        // 支援 YYYY-MM（月份）或 YYYY-MM-DD（單日）
        const isMonth = false;
        let DateS = '';
        let DateE = '';
        if (isMonth) {
            const [yStr, mStr] = monthStr.split('-');
            const y = Number(yStr);
            const m = Number(mStr);
            const end = new Date(y, m, 0);
            const mm = String(m).padStart(2, '0');
            const ddEnd = String(end.getDate()).padStart(2, '0');
            DateS = `${y}-${mm}-01`;
            DateE = `${y}-${mm}-${ddEnd}`;
        } else if (/^\d{4}-\d{2}-\d{2}$/.test(monthStr)) {
            DateS = monthStr;
            DateE = monthStr;
        }

        // 同時抓取：已送審(可加日期區間) + 未送審(不支援日期參數，回來再過濾)
        const [approvedRes, unApprovedRes] = await Promise.all<Promise<ApiResponse<FeeApply[]>>>([
            get<FeeApply[]>(urlApproved, { DateS, DateE, PaymentTypeId: 0 }),
            get<FeeApply[]>(urlUnApproved, {})
        ]);

        let list: FeeApply[] = [];
        if (approvedRes.StatusCode === 200) list = list.concat(approvedRes.Data || []);
        if (unApprovedRes.StatusCode === 200) list = list.concat(unApprovedRes.Data || []);

        const dayStr = monthStr;
        feeApplyItems.value = (list || [])
            .filter(i => i.Type === '福利金')
            .filter(i => {
                const invDay = i.InvoiceDate ? formatDateToString(i.InvoiceDate, { pattern: 'YYYY-MM-DD' }) : '';
                return invDay === dayStr;
            });
    };

    const expenseCount = computed(() => (feeApplyItems.value || []).filter(i => (i as any).Type === '福利金').length);
    const expenseTotal = computed(() => (feeApplyItems.value || []).filter(i => (i as any).Type === '福利金').reduce((sum, i) => sum + (((i as any).Count || 0) * ((i as any).Price || 0)), 0));
    // 移除當日福利金統計（改以表格直接呈現支出明細）

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
