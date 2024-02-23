<template>
    <v-dialog v-model="dialogVisible" max-width="800px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <span class="text-h8 font-weight-bold text-primary" align-center>{{formTitle}}</span>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <v-form ref="feeApplyFormRef">
                    <v-container>
                        <v-row>
                            <v-col cols="4">
                                <div class="font-weight-medium">品名</div>
                                <v-text-field v-model="feeApplyForm.ProductName"
                                              :rules="rules.required"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="4">
                                <div class="font-weight-medium">類別</div>
                                <v-select v-model="feeApplyForm.Type"
                                          :rules="rules.required"
                                          :items="typeItems"
                                          item-text="title"
                                          item-value="value"
                                          density="compact"
                                          variant="outlined"
                                          hide-details="auto"></v-select>
                            </v-col>
                            <v-col cols="4">
                                <div class="font-weight-medium">單據日期</div>
                                <v-text-field v-model="feeApplyForm.InvoiceDate"
                                              :rules="rules.required"
                                              density="compact"
                                              variant="outlined"
                                              type="date"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                        </v-row>
                        <v-row>
                            <v-col cols="4">
                                <div class="font-weight-medium">發票號碼</div>
                                <v-text-field v-model="feeApplyForm.InvoiceNumber"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="4">
                                <div class="font-weight-medium">收據編號</div>
                                <v-text-field v-model="feeApplyForm.ReceiptNumber"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="4">
                                <div class="font-weight-medium">單位</div>
                                <v-select v-model="feeApplyForm.Unit"
                                          :rules="rules.required"
                                          :items="unitItems"
                                          item-text="title"
                                          item-value="value"
                                          density="compact"
                                          variant="outlined"
                                          hide-details="auto"></v-select>
                            </v-col>
                        </v-row>
                        <v-row>
                            <v-col cols="4">
                                <div class="font-weight-medium">數量</div>
                                <v-text-field v-model="feeApplyForm.Count"
                                              :rules="rules.required"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="4">
                                <div class="font-weight-medium">單價</div>
                                <v-text-field v-model="feeApplyForm.Price"
                                              :rules="rules.required"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="4">
                                <div class="font-weight-medium">備註</div>
                                <v-text-field v-model="feeApplyForm.Memo"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                        </v-row>
                    </v-container>
                </v-form>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="primary" variant="flat"  @click="save" :loading="loading">儲存</v-btn>
                <v-btn color="primary" variant="outlined"  @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>


<script setup lang="ts">
    import { ref, defineEmits, defineProps, onMounted, watch } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type FeeApplyViewModel, type FeeApply, type PaymentType,type FeeApplyApprovalViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => FeeApplyViewModel | null,
            default: null,
        },
        edit: {
            type: Object as () => FeeApply | null,
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
        'formResult': [val: string],
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    };

    const formTitle = ref('');
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const feeApplyFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const paymentItems = ref<SelectedOption[]>([]);
    const typeItems = ref([
        { title: '請選擇費用類型', value: '' },
        { title: '差旅', value: '差旅' },
        { title: '採購', value: '採購' },
        { title: '其它', value: '其它' }
    ]);
    const unitItems = ref([
        { title: '式', value: '式' },
        { title: '件', value: '件' },
        { title: '台', value: '台' }
    ]);
    const feeApplyForm = ref<FeeApplyViewModel>({
        Id: 0,
        ProductName: '',
        Type: '',
        Unit: '',
        Count: 0,
        Price: 0,
        ReceiptNumber: '',
        InvoiceNumber: '',
        InvoiceDate: '',
        Memo: '',
        UserInfoId: 0,
        PaymentTypeId: 0,
        FeeApplyApprovalId: 0
    });
    const feeApplyApprovalForm = ref<FeeApplyApprovalViewModel>({
        Id: 0,
        FeeApplyName: '',
        Total: 0,
        ApprovalStatus: false,
        ApprovalDate: '',
        ApprovalContent: '',
        PaymentStatus: false,
        PaymentDate: '',
        ProjectManagementId:0,
        InvoiceId: []
    });


    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增費用項目";
            feeApplyForm.value = newVal;
            feeApplyForm.value.Unit = "式";
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = "編輯費用項目";
            feeApplyForm.value = newVal;
            feeApplyForm.value.InvoiceDate = formatDateToString(newVal.InvoiceDate, { pattern: 'YYYY-MM-DD' });
        }
    });

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });


    onMounted(async () => {
        await getPaymentType();
    });

    const getPaymentType = async () => {
        const url = '/api/Main/FeeApply/GetPaymentType';

        try {
            const response: ApiResponse<PaymentType[]> = await get<PaymentType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TypeName,
                        value: item.Id,
                    }));
                    paymentItems.value = [{ text: '請選擇', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const save = () => {
        if (feeApplyForm.value.Id === 0) {
            addData();
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const { valid } = await feeApplyFormRef.value?.validate();
        if (!valid) return;

        const url = '/api/Main/FeeApply';
        const data = feeApplyForm.value;

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                confirmResult(true);
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };
    
    const updateData = async () => {
        const { valid } = await feeApplyFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/FeeApply';
        const data = feeApplyForm.value;

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
        loading.value = false;
    };

    const addFeeApplyApproval = async (Id: number) => {
        const { valid } = await feeApplyFormRef.value?.validate();
        if (!valid) return;

        const url = '/api/Main/FeeApplyApproval';
        const data = {
            ...feeApplyApprovalForm.value,
            PaymentDate: feeApplyApprovalForm.value.PaymentDate == '' ? null : feeApplyApprovalForm.value.PaymentDate,
            ApprovalDate: feeApplyApprovalForm.value.PaymentDate == '' ? null : feeApplyApprovalForm.value.PaymentDate,
            InvoiceId: [Id]
        };

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                confirmResult(true);
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };
</script>