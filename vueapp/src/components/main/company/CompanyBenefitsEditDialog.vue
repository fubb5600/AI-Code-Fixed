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
                    <v-form ref="companyBenefitsFormRef">
                        <v-row class="pb-4">
                            <v-col cols="3">
                                <div class="font-weight-bold">帳上餘額</div>
                                <v-text-field v-model="Balance"
                                              density="compact"
                                              variant="outlined"
                                              readonly>
                                </v-text-field>
                            </v-col>
                            <v-col cols="3">
                                <div class="font-weight-bold">收入金額</div>
                                <v-text-field v-model="IncomeBalance"
                                              density="compact"
                                              variant="outlined"
                                              >
                                </v-text-field>
                            </v-col>
                            <v-col cols="3">
                                <div class="font-weight-bold">收入日期</div>
                                <v-text-field v-model="IEDDate"
                                              :rules="rules.required"
                                              type="date"
                                              density="compact"
                                              variant="outlined">
                                </v-text-field>
                            </v-col>

                            <v-col cols="2">
                                <v-btn color="primary" variant="flat" size="large" class="mt-6" :loading="loading" @click="quickAddIncome">確定新增</v-btn>
                            </v-col>
                        </v-row>
                    </v-form>

                    <div v-if="show">
                        <row class="d-flex align-center gap-2 mt-5">
                            <v-btn color="primary" variant="flat" size="large" v-bind="props" prepend-icon="mdi-plus" @click="addIncome">收入</v-btn>
                            <v-btn color="error" variant="flat" size="large" prepend-icon="mdi-minus" @click="addExpense">支出</v-btn>
                        </row>
                        <v-data-table :headers="headers"
                                      :items="companyBenefitsData">
                            <template v-slot:top>
                                <v-toolbar flat>
                                    <v-toolbar-title> {{ formatDateToString(IEDDate,{ pattern: 'YYYY-MM-DD' }) }} 收支明細表</v-toolbar-title>
                                </v-toolbar>
                            </template>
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
                            <template v-slot:item.Action="{ item }">
                                <v-icon class="me-2" size="small" @click="editItem(item)"> mdi-pencil </v-icon>
                                <v-icon size="small" @click="deleteItem(item.Id)"> mdi-delete </v-icon>
                            </template>
                        </v-data-table>
                    </div>
                </v-container>
            </v-card-text>
        </v-card>
    </v-dialog>


    <ExpenseFormDialog v-model="expenseFormDialog.visible" @result="companyBenefitsFormDialogResult" :add="expenseFormDialog.add" :edit="expenseFormDialog.edit" />
    <IncomeFormDialog v-model="incomeFormDialog.visible" @result="companyBenefitsFormDialogResult" :add="incomeFormDialog.add" :edit="incomeFormDialog.edit" />
    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
</template>

<script setup lang="ts">
    import { ref, onMounted,watch } from 'vue';
    import { get, post, del, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type CompanyBenefits, type CompanyBenefitsViewModel, type CompanyBenefitsQueryViewModel, type CompanyBenefitsStatisticsViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { type CompanyBenefitsFormDialogConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForBenefitsType } from '@/utils/conversionUtils';

    import DeleteDialog from '@/components/DeleteDialog.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import ExpenseFormDialog from '@/components/main/company/components/ExpenseFormDialog.vue';
    import IncomeFormDialog from '@/components/main/company/components/IncomeFormDialog.vue';

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => CompanyBenefitsViewModel | null,
            default: null,
        },
        edit: {
            type: Object as () => CompanyBenefitsStatisticsViewModel | null,
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: boolean],
        'result': [val: boolean],
        'delete': [val: number]
    }>();


    const actionMode = ref('');
    const formTitle = ref('');
    const show = ref(false);
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const Balance = ref(0);
    const IncomeBalance = ref(0);
    const IEDDate = ref('');
    const companyBenefitsFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const companyBenefitsData = ref<CompanyBenefits[] | null>([]);
    const companyBenefitsAllData = ref<CompanyBenefits[] | null>([]);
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
        { title: '', key: 'Type' },
        { title: '收支日期', key: 'IEDate' },
        { title: '單據(發票)號碼', key: 'ReceiptNumber', sortable: false },
        { title: '類別', key: 'ProductType', sortable: false },
        { title: '項目', key: 'ProductName', sortable: false },
        { title: '金額', key: 'Price' },
        { title: '動作', key: 'Action', sortable: false ,align:'center'},
    ]);
    const expenseFormDialog = ref<CompanyBenefitsFormDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const incomeFormDialog = ref<CompanyBenefitsFormDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        formTitle.value = '新增支出';
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = '編輯收支';
            IEDDate.value = newVal.MonthYear;
            companyBenefitsData.value = (newVal.CompanyBenefits || []).map(it => ({
                ...it,
                Type: it.Type === '收入' ? 'Income' : it.Type === '支出' ? 'Expense' : it.Type
            }));
            show.value = true;
        }
    });


    onMounted(async () => {
        await searchAllItem(); // 計算帳上餘額
    });

    const searchItem = async () => {
        const { valid } = await companyBenefitsFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/CompanyBenefits';
        const param: CompanyBenefitsQueryViewModel = {
            DateS: '', 
            DateE: '', 
            IEDate: IEDDate.value
        };

        try {
            const response: ApiResponse<CompanyBenefits[]> = await get<CompanyBenefits[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data || [];
                companyBenefitsData.value = data.map(it => ({
                    ...it,
                    Type: it.Type === '收入' ? 'Income' : it.Type === '支出' ? 'Expense' : it.Type
                }));
                show.value = true;
            } else {
                companyBenefitsData.value = [];
            }

            // 不合併 FeeApply 至 CompanyBenefits，避免重複統計
        } catch (error: any) {
            confirmResult(false);
        }

        loading.value = false;
    };

    const searchAllItem = async () => {
        const url = '/api/Main/CompanyBenefits';

        loading.value = true;

        try {
            const response: ApiResponse<CompanyBenefits[]> = await get<CompanyBenefits[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data || [];
                companyBenefitsAllData.value = data.map(it => ({
                    ...it,
                    Type: it.Type === '收入' ? 'Income' : it.Type === '支出' ? 'Expense' : it.Type
                }));
                calculateBalance();
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/CompanyBenefits';
        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
                await searchAllItem(); 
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

    const quickAddIncome = async () => {
        const { valid } = await companyBenefitsFormRef.value?.validate();
        if (!valid) return;
        
        if (!IncomeBalance.value || IncomeBalance.value <= 0) {
            openErrorDialog('請輸入有效的收入金額');
            return;
        }

        loading.value = true;
        actionMode.value = '新增';

        const url = '/api/Main/CompanyBenefits';
        const data: CompanyBenefitsViewModel = {
            Id: 0,
            Type: 'Income',
            IEDate: new Date(IEDDate.value).toISOString().split('T')[0],
            ReceiptNumber: '',
            ProductName: '收入',
            ProductType: '收入',
            Price: IncomeBalance.value,
            Memo: '',
            UserInfoId: 0
        };

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                openSuccessDialog('收入新增成功！');
                IncomeBalance.value = 0;
                await searchAllItem();
                await searchItem();
            } else {
                openErrorDialog('收入新增失敗！');
            }
        } catch (error: any) {
            openErrorDialog('收入新增失敗：' + error.message);
        }

        loading.value = false;
    };

    const addIncome = async () => {
        // 直接調用快速新增收入功能，不打開表單對話框
        await quickAddIncome();
        // 新增成功後關閉對話框，跳轉到外面的大表
        closeDialog();
    };

    const addExpense = () => {
        actionMode.value = '新增';
        expenseFormDialog.value.add = Object.assign({}, defaultData.value);
        expenseFormDialog.value.add = { ...defaultData.value, Type: 'Expense', IEDate: IEDDate.value };
        expenseFormDialog.value.visible = true;
    };

    const editItem = (item: CompanyBenefits) => {
        actionMode.value = '更新';

        if (item.Type == 'Income') {
            incomeFormDialog.value.edit = item;
            incomeFormDialog.value.visible = true;
        }
        else {
            expenseFormDialog.value.edit =item;
            expenseFormDialog.value.visible = true;
        }
    };

    const deleteItem = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const companyBenefitsFormDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchAllItem();
            await searchItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const calculateBalance = () => {
        if (companyBenefitsAllData.value?.length === 0) {
            return 0;
        }

        let income = 0;
        let expense = 0;

        companyBenefitsAllData.value?.forEach(item => {
            if (item.Type === 'Income') {
                income += item.Price;
            } else if (item.Type === 'Expense' && item.ProductName === '支出') {
                expense += item.Price;
            }
        });

        Balance.value = income - expense; // 計算餘額
        
        return Balance;
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const closeDialog = () => {
        show.value = false;
        emit('update:modelValue', !dialogVisible.value);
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
