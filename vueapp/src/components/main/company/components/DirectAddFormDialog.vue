<template>
    <v-dialog v-model="dialogVisible" max-width="1100px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <!-- 收入：簡單表單 -->
                <div v-if="isIncome">
                    <v-container>
                        <v-form ref="companyBenefitsFormRef">
                            <span class="text-h5 font-weight-regular">新增收入項目</span>
                            <v-row class="mt-5">
                                <v-col cols="12">
                                    <div class="font-weight-medium mb-2">帳上餘額</div>
                                    <v-text-field v-model="props.accountBalance"
                                                  density="compact"
                                                  variant="outlined"
                                                  hide-details="auto"
                                                  readonly></v-text-field>
                                </v-col>
                            </v-row>
                            <v-row>
                                <v-col cols="12">
                                    <div class="font-weight-medium">收入金額</div>
                                    <v-text-field v-model="companyBenefitsForm.Price"
                                                  :rules="rules.required"
                                                  density="compact"
                                                  variant="outlined"
                                                  hide-details="auto"
                                                  type="number"
                                                  clearable></v-text-field>
                                </v-col>
                            </v-row>
                            <v-row>
                                <v-col cols="12">
                                    <div class="font-weight-medium">收入日期</div>
                                    <v-text-field v-model="companyBenefitsForm.IEDate"
                                                  :rules="rules.required"
                                                  density="compact"
                                                  variant="outlined"
                                                  hide-details="auto"
                                                  type="date"
                                                  clearable></v-text-field>
                                </v-col>
                            </v-row>
                            <!-- 隱藏的收入項目名稱和收入類別欄位 -->
                            <input type="hidden" v-model="companyBenefitsForm.ProductName" />
                            <input type="hidden" v-model="companyBenefitsForm.ProductType" />

                        </v-form>
                    </v-container>
                </div>

                <!-- 支出：步驟式表單 -->
                <div v-else>
                    <v-stepper v-model="step" flat>
                        <v-stepper-header color="secondary">
                            <v-stepper-item title="費用歸屬" :value="1" color="secondary" :complete="step > 1" />
                            <v-divider></v-divider>
                            <v-stepper-item title="建立費用項目" :value="2" color="secondary" />
                            <v-divider></v-divider>
                            <v-stepper-item title="申請" :value="3" color="secondary" />
                        </v-stepper-header>
                        <v-divider></v-divider>
                        <v-stepper-window>
                            <v-stepper-window-item :value="1">
                                <v-container>
                                    <v-form ref="companyBenefitsFormRef">
                                        <span class="text-h5 font-weight-regular">費用歸屬</span>
                                        <div class="font-weight-medium mt-5">請選擇類別</div>
                                        <v-text-field v-model="companyBenefitsForm.ProductType"
                                                      :rules="rules.required"
                                                      density="compact"
                                                      variant="outlined"
                                                      hide-details="auto"
                                                      readonly></v-text-field>
                                        <div class="font-weight-medium mt-5">單據日期</div>
                                        <v-text-field v-model="companyBenefitsForm.IEDate"
                                                      :rules="rules.required"
                                                      density="compact"
                                                      variant="outlined"
                                                      hide-details="auto"
                                                      type="date"
                                                      clearable></v-text-field>
                                    </v-form>
                                </v-container>
                            </v-stepper-window-item>
                            <v-stepper-window-item :value="2">
                                <v-container>
                                    <span class="text-h5 font-weight-regular">建立支出項目</span>
                                    


                                    <v-tooltip location="end">
                                        <template v-slot:activator="{ props }">
                                            <v-btn color="secondary" variant="flat" v-bind="props" prepend-icon="mdi-plus" @click="addExpenseItem">
                                                新增費用
                                            </v-btn>
                                        </template>
                                        新增支出項目
                                    </v-tooltip>

                                    <v-card class="custom-outlined-card mt-8" variant="outlined">
                                        <v-card-title class="d-flex align-center ma-2">
                                            <span>支出項目</span>
                                        </v-card-title>
                                        <div class="content-box mt-3 bg-white" v-show="expenseItems.length === 0"></div>
                                        
                                        

                                        <!--支出項目表格-->
                                        <v-card-item v-if="expenseItems.length > 0">
                                            <v-data-table :headers="expenseHeaders"
                                                          :items="expenseItems"
                                                          :sort-by="[{ key: 'date', order: 'desc' }]">
                                                <template v-slot:item.subtotal="{ item }">
                                                    <td>{{ item.quantity * item.price }}</td>
                                                </template>
                                                <template v-slot:item.actions="{ item, index }">
                                                    <v-icon color="primary" @click="editExpenseItem(index)">mdi-lead-pencil</v-icon>
                                                    <v-icon color="primary" @click="deleteExpenseItem(index)">mdi-delete</v-icon>
                                                </template>
                                            </v-data-table>
                                        </v-card-item>

                                        <!--總計-->
                                        <v-card-title class="d-flex align-center content-box2">
                                            <span class="text-h6 font-weight-bold">總計</span>
                                            <v-spacer></v-spacer>
                                            <span class="text-h6 font-weight-regular mr-8">TWD</span>
                                            <span class="text-h5 font-weight-medium mr-6">{{ totalAmount }}</span>
                                        </v-card-title>
                                    </v-card>
                                </v-container>
                            </v-stepper-window-item>
                            <v-stepper-window-item :value="3">
                                <v-container>
                                    <span class="text-h5 font-weight-regular">支出事由</span>
                                    <div class="font-weight-medium mt-5">填入支出說明或其他備註</div>
                                    <v-text-field v-model="companyBenefitsForm.Memo"
                                                  density="compact"
                                                  variant="outlined"
                                                  clearable></v-text-field>
                                </v-container>
                            </v-stepper-window-item>
                        </v-stepper-window>
                    </v-stepper>
                </div>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <!-- 收入按鈕 -->
                <template v-if="isIncome">
                    <v-btn color="grey-lighten-2" variant="flat" size="large" @click="addDirectToTable" :loading="loading">確定新增</v-btn>
                </template>
                <!-- 支出按鈕 -->
                <template v-else>
                    <v-btn color="secondary" variant="flat" size="large" v-if="step < 2" @click="nextStep">下一步</v-btn>
                    <v-btn color="secondary" variant="flat" size="large" v-if="step > 1" @click="step--">上一步</v-btn>
                    <v-btn color="grey-lighten-2" variant="flat" size="large" v-if="step == 2" @click="handleNextStep" :loading="loading">下一步，填寫事由</v-btn>
                    <v-btn color="grey-lighten-2" variant="flat" size="large" v-if="step > 2" @click="addDirectToTable" :loading="loading">確定新增</v-btn>
                </template>
                <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>

    <!-- 支出項目表單對話框 -->
    <v-dialog v-model="expenseFormDialog" max-width="800px" persistent>
        <v-card>
            <v-card-title class="text-h5">{{ editingExpenseIndex >= 0 ? '編輯' : '新增' }}費用項目</v-card-title>

            <v-card-text>
                <v-container>
                    <v-row>
                        <v-col cols="4">
                            <div class="font-weight-medium">品名</div>
                            <v-text-field v-model="expenseForm.productName"
                                          density="compact"
                                          variant="outlined"
                                          hide-details="auto"
                                          clearable></v-text-field>
                        </v-col>
                        <v-col cols="4">
                            <div class="font-weight-medium">類別</div>
                            <v-text-field model-value="福利金"
                                          density="compact"
                                          variant="outlined"
                                          hide-details="auto"
                                          readonly></v-text-field>
                        </v-col>
                        <v-col cols="4">
                            <div class="font-weight-medium">單據日期</div>
                            <v-text-field :model-value="companyBenefitsForm.IEDate"
                                          density="compact"
                                          variant="outlined"
                                          hide-details="auto"
                                          type="date"
                                          readonly></v-text-field>
                        </v-col>
                    </v-row>
                    <v-row>
                        <v-col cols="4">
                            <div class="font-weight-medium">發票號碼</div>
                            <v-text-field v-model="expenseForm.invoiceNumber"
                                          density="compact"
                                          variant="outlined"
                                          hide-details="auto"
                                          clearable></v-text-field>
                        </v-col>
                        <v-col cols="4">
                            <div class="font-weight-medium">收據編號</div>
                            <v-text-field v-model="expenseForm.receiptNumber"
                                          density="compact"
                                          variant="outlined"
                                          hide-details="auto"
                                          clearable></v-text-field>
                        </v-col>
                        <v-col cols="4">
                            <div class="font-weight-medium">單位</div>
                            <v-select v-model="expenseForm.unit"
                                      :items="['式', '件', '台']"
                                      density="compact"
                                      variant="outlined"
                                      hide-details="auto"
                                      clearable></v-select>
                        </v-col>
                    </v-row>
                    <v-row>
                        <v-col cols="4">
                            <div class="font-weight-medium">數量</div>
                            <v-text-field v-model="expenseForm.quantity"
                                          density="compact"
                                          variant="outlined"
                                          hide-details="auto"
                                          type="number"
                                          clearable></v-text-field>
                        </v-col>
                        <v-col cols="4">
                            <div class="font-weight-medium">單價</div>
                            <v-text-field v-model="expenseForm.price"
                                          density="compact"
                                          variant="outlined"
                                          hide-details="auto"
                                          type="number"
                                          clearable></v-text-field>
                        </v-col>
                        <v-col cols="4">
                            <div class="font-weight-medium">備註</div>
                            <v-text-field v-model="expenseForm.remarks"
                                          density="compact"
                                          variant="outlined"
                                          hide-details="auto"
                                          clearable></v-text-field>
                        </v-col>
                    </v-row>
                </v-container>
            </v-card-text>
            <v-card-actions class="justify-end">
                <v-btn color="primary" variant="flat" @click="saveExpenseItem">儲存</v-btn>
                <v-btn color="secondary" variant="outlined" @click="expenseFormDialog = false">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>


<script setup lang="ts">
    import { ref, watch, computed } from 'vue';
    import { post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type CompanyBenefits, type CompanyBenefitsViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';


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
            type: Object as () => CompanyBenefits | null,
            default: null,
        },
        accountBalance: {
            type: Number,
            default: 0,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: boolean],
        'result': [val: boolean],
        'addToTable': [item: CompanyBenefits],
    }>();


    const formTitle = ref('');
    const rules = ref(RULES);
    const dialogVisible = ref(false);
    const loading = ref(false);
    const step = ref(1);
    const companyBenefitsFormRef = ref<HTMLFormElement | null>(null);
    // accountBalance现在从props获取，不需要ref
    const typeOptions = ref([
        { title: '收入', value: 'Income' },
        { title: '支出', value: 'Expense' }
    ]);
    // 移除categoryItems，因為類別固定為福利金管銷
    const companyBenefitsForm = ref<CompanyBenefits>({
        Id: 0,
        Type: '',
        IEDate: new Date().toISOString().split('T')[0], // 設置預設為今天日期
        ReceiptNumber: '',
        ProductName: '',
        ProductType: '',
        Price: 0,
        Memo: '',
        UserInfoId: 0
    });

    // 支出項目相關數據
    const expenseItems = ref<any[]>([]);
    const expenseFormDialog = ref(false);
    const editingExpenseIndex = ref(-1);
    const expenseForm = ref({
        productName: '',
        category: '',
        invoiceNumber: '',
        receiptNumber: '',
        unit: '',
        quantity: 0,
        price: 0,
        remarks: ''
    });

    // 支出項目表格標題
    const expenseHeaders = ref([
        { title: '品名', key: 'productName', sortable: false },
        { title: '類別', key: 'category', sortable: false },
        { title: '發票號碼', key: 'invoiceNumber', sortable: false },
        { title: '收據編號', key: 'receiptNumber', sortable: false },
        { title: '單位', key: 'unit', sortable: false },
        { title: '數量', key: 'quantity', sortable: false },
        { title: '單價', key: 'price', sortable: false },
        { title: '小計', key: 'subtotal', sortable: false },
        { title: '操作', key: 'actions', sortable: false }
    ]);

    const isIncome = computed(() => companyBenefitsForm.value.Type === 'Income');

    // 計算總金額
    const totalAmount = computed(() => {
        return expenseItems.value.reduce((sum, item) => sum + (item.quantity * item.price), 0);
    });

    // 支出項目相關方法
    const addExpenseItem = () => {
        editingExpenseIndex.value = -1;
        expenseForm.value = {
            productName: '',
            category: '福利金管銷',
            invoiceNumber: '',
            receiptNumber: '',
            unit: '',
            quantity: 0,
            price: 0,
            remarks: ''
        };
        expenseFormDialog.value = true;
    };

    const editExpenseItem = (index: number) => {
        editingExpenseIndex.value = index;
        expenseForm.value = { ...expenseItems.value[index] };
        expenseFormDialog.value = true;
    };

    const deleteExpenseItem = (index: number) => {
        expenseItems.value.splice(index, 1);
    };

    const saveExpenseItem = () => {
        // 確保類別始終為福利金管銷
        const itemToSave = { ...expenseForm.value, category: '福利金管銷' };
        
        if (editingExpenseIndex.value >= 0) {
            expenseItems.value[editingExpenseIndex.value] = itemToSave;
        } else {
            expenseItems.value.push(itemToSave);
        }
        expenseFormDialog.value = false;
    };

    const handleNextStep = () => {
        // 更新總金額到主表單
        companyBenefitsForm.value.Price = totalAmount.value;
        step.value++;
    };

    const nextStep = async () => {
        if (step.value === 1) {
            const { valid } = await companyBenefitsFormRef.value?.validate();
            if (valid) {
                step.value++;
            }
        } else {
            step.value++;
        }
    };

    const closeDialog = () => {
        dialogVisible.value = false;
        emit('update:modelValue', false);
        // 重置表單和步驟
        step.value = 1;
        expenseItems.value = [];
        // 重置表單為初始狀態
        companyBenefitsForm.value = {
            Id: 0,
            Type: '',
            IEDate: new Date().toISOString().split('T')[0],
            ReceiptNumber: '',
            ProductName: '',
            ProductType: '',
            Price: 0,
            Memo: '',
            UserInfoId: 0
        };
    };

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
        if (newVal && !isIncome.value) {
            step.value = 1; // 只有支出才重置步驟
        }
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = newVal.Type === 'Income' ? '新增收入' : '新增支出';
            companyBenefitsForm.value = newVal;
            
            // 確保日期有值，如果沒有則設置為今天
            if (newVal.IEDate) {
                companyBenefitsForm.value.IEDate = formatDateToString(newVal.IEDate, { pattern: 'YYYY-MM-DD' });
            } else {
                companyBenefitsForm.value.IEDate = new Date().toISOString().split('T')[0];
            }
            
            // 只有支出才設置固定類別為福利金
            if (newVal.Type === 'Expense') {
                companyBenefitsForm.value.ProductType = '福利金';
                // 確保 ProductName 有值
                if (!companyBenefitsForm.value.ProductName) {
                    companyBenefitsForm.value.ProductName = '支出';
                }
                // 備註保持使用者輸入
            }
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = newVal.Type === 'Income' ? "編輯收入" : "編輯支出";
            companyBenefitsForm.value = newVal;
            companyBenefitsForm.value.IEDate = formatDateToString(newVal.IEDate, { pattern: 'YYYY-MM-DD' });
        }
    });

    // 監聽 Type 變化，自動設置相關欄位
    watch(() => companyBenefitsForm.value.Type, (newType) => {
        if (newType === 'Expense') {
            companyBenefitsForm.value.ProductType = '福利金';
            if (!companyBenefitsForm.value.ProductName) {
                companyBenefitsForm.value.ProductName = '支出';
            }
        } else if (newType === 'Income') {
            // 收入類型時，確保欄位有預設值但允許用戶修改
            if (!companyBenefitsForm.value.ProductType) {
                companyBenefitsForm.value.ProductType = '收入';
            }
            if (!companyBenefitsForm.value.ProductName || companyBenefitsForm.value.ProductName === '支出') {
                companyBenefitsForm.value.ProductName = '收入';
            }
        }
    });

    const addDirectToTable = async () => {
        const { valid } = await companyBenefitsFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        if (!isIncome.value) {
            companyBenefitsForm.value.Price = totalAmount.value;
        }

        emit('addToTable', companyBenefitsForm.value);
        
        if (companyBenefitsForm.value?.Id === 0) {
            addData();
        } else {
            updateData();
        }
    };

    const addData = async () => {
        const url = '/api/Main/CompanyBenefits';
        
        console.log('Original form data before processing:', companyBenefitsForm.value);
        
        // 確保日期欄位有值
        if (!companyBenefitsForm.value.IEDate) {
            companyBenefitsForm.value.IEDate = new Date().toISOString().split('T')[0];
            console.log('Set default date:', companyBenefitsForm.value.IEDate);
        }
        
        // 數據驗證和格式化
        const data = {
            ...companyBenefitsForm.value,
            Price: Number(companyBenefitsForm.value.Price) || 0,
            UserInfoId: Number(companyBenefitsForm.value.UserInfoId) || 0
        };
        
        console.log('Processed data:', data);
        
        // 驗證必填欄位
        if (!data.Type || !data.IEDate || !data.ProductName || !data.ProductType) {
            console.error('Missing required fields:', {
                Type: data.Type,
                IEDate: data.IEDate,
                ProductName: data.ProductName,
                ProductType: data.ProductType
            });
            confirmResult(false);
            loading.value = false;
            return;
        }
        
        console.log('Sending data to API:', data);
        console.log('JWT Token:', localStorage.getItem('jwtToken') ? 'Present' : 'Missing');
        console.log('User Data:', localStorage.getItem('userData'));
        console.log('API URL:', url);

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                confirmResult(true);
            }
            else {
                console.error('API Error:', response.Message || response);
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error('Network Error Details:', {
                message: error.message,
                response: error.response,
                status: error.response?.status,
                data: error.response?.data,
                fullError: error
            });
            confirmResult(false);
        }

        loading.value = false;
    };

    const updateData = async () => {
        const url = '/api/Main/CompanyBenefits';
        const data = companyBenefitsForm.value;

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            } else {
                console.error('API Error:', response.Message || response);
                confirmResult(false);
            }
        } catch (error: any) {
            console.error('Network Error:', error.message || error);
            confirmResult(false);
        }
        loading.value = false;
    };

    

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };
</script>
