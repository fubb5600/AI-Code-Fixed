<template>
    <v-dialog v-model="dialogVisible" max-width="1200px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-eye-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>福利金預覽：{{ previewDate }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>

            <v-card-text>
                <v-container>
                    <!-- 收支紀錄 (CompanyBenefits) -->
                    <div class="font-weight-bold mb-2">收支紀錄（CompanyBenefits）</div>
                    <v-data-table :headers="cbHeaders" :items="companyBenefitsItems">
                        <template v-slot:item.IEDate="{ value }">
                            <td>{{ formatDateToString(value, { pattern: 'YYYY-MM-DD' }) }}</td>
                        </template>
                        
                    </v-data-table>

                    <!-- 福利金申請 (FeeApply) -->
                    <div class="font-weight-bold mt-8 mb-2">福利金申請（FeeApply）</div>
                    <FeeApplyTable :data="feeApplyItems" func="" />
                </v-container>
            </v-card-text>

            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch, onMounted } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { formatDateToString } from '@/utils/momentUtils';
    import { type CompanyBenefits, type CompanyBenefitsQueryViewModel, type FeeApply } from '@/types/apiInterface';
    import FeeApplyTable from '@/components/main/fee/FeeApplyTable.vue';

    const props = defineProps({
        modelValue: { type: Boolean, required: true },
        date: { type: String, required: true }
    });

    const emit = defineEmits<{ 'update:modelValue': [val: Boolean] }>();

    const dialogVisible = ref(false);
    const previewDate = ref('');

    const companyBenefitsItems = ref<CompanyBenefits[] | null>([]);
    const feeApplyItems = ref<FeeApply[] | null>([]);

    const cbHeaders = ref([
        { title: '項目', key: 'ProductName', align: 'start', sortable: false },
        { title: '金額', key: 'Price' },
        { title: '日期', key: 'IEDate' }
    ]);

    const loadCompanyBenefits = async (dateStr: string) => {
        const url = '/api/Main/CompanyBenefits';
        // 支援 YYYY-MM（月份）或 YYYY-MM-DD（單日）
        const isMonth = /^\d{4}-\d{2}$/.test(dateStr);
        let param: CompanyBenefitsQueryViewModel;
        if (isMonth) {
            const [yStr, mStr] = dateStr.split('-');
            const y = Number(yStr);
            const m = Number(mStr);
            const start = new Date(y, m - 1, 1);
            const end = new Date(y, m, 0);
            const mm = String(m).padStart(2, '0');
            const ddEnd = String(end.getDate()).padStart(2, '0');
            param = { DateS: `${y}-${mm}-01`, DateE: `${y}-${mm}-${ddEnd}`, IEDate: '' };
        } else {
            param = { DateS: '', DateE: '', IEDate: dateStr };
        }
        const response: ApiResponse<CompanyBenefits[]> = await get<CompanyBenefits[]>(url, param);
        if (response.StatusCode === 200) {
            companyBenefitsItems.value = (response.Data || []);
        } else {
            companyBenefitsItems.value = [];
        }
    };

    const loadFeeApply = async (dateStr: string) => {
        const urlApproved = '/api/Main/FeeApply';
        const urlUnApproved = '/api/Main/FeeApply/GetUnApproval1';
        const isMonth = false;
        let DateS = '';
        let DateE = '';
        DateS = dateStr;
        DateE = dateStr;
        // 同時抓取：已送審(可帶日期區間) + 未送審(不支援日期參數)，回來再以前端過濾
        const [approvedRes, unApprovedRes] = await Promise.all<Promise<ApiResponse<FeeApply[]>>>([
            get<FeeApply[]>(urlApproved, { DateS, DateE, PaymentTypeId: 0 }),
            get<FeeApply[]>(urlUnApproved, {})
        ]);
        let list: FeeApply[] = [];
        if (approvedRes.StatusCode === 200) list = list.concat(approvedRes.Data || []);
        if (unApprovedRes.StatusCode === 200) list = list.concat(unApprovedRes.Data || []);
        feeApplyItems.value = (list || [])
            .filter(i => i.Type === '福利金')
            .filter(i => {
                const invDay = i.InvoiceDate ? formatDateToString(i.InvoiceDate, { pattern: 'YYYY-MM-DD' }) : '';
                return invDay === dateStr;
            });
    };

    const refresh = async () => {
        if (!props.date) return;
        previewDate.value = props.date;
        await Promise.all([
            loadCompanyBenefits(props.date),
            loadFeeApply(props.date)
        ]);
    };

    watch(() => props.modelValue, async (val) => {
        dialogVisible.value = val;
        if (val) {
            await refresh();
        }
    });

    watch(() => props.date, async (d) => {
        if (dialogVisible.value && d) {
            previewDate.value = d;
            await refresh();
        }
    });

    onMounted(async () => {
        if (props.modelValue) {
            await refresh();
        }
    });

    const closeDialog = () => {
        emit('update:modelValue', false);
    };
</script>

<style scoped>
</style>
