<template>
    <v-dialog v-model="dialogVisible" max-width="800px">
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <v-form ref="companyBenefitsFormRef">
                    <v-container>
                        <v-row>
                            <v-col cols="6">
                                <div class="font-weight-medium">收款日期</div>
                                <v-text-field v-model="companyBenefitsForm.IEDate"
                                              :rules="rules.required"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              type="date"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">收入類別</div>
                                <v-text-field v-model="companyBenefitsForm.ProductType"
                                              :rules="rules.required"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">收入品項</div>
                                <v-text-field v-model="companyBenefitsForm.ProductName"
                                              :rules="rules.required"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">收入金額</div>
                                <v-text-field v-model="companyBenefitsForm.Price"
                                              :rules="rules.required"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">單據(發票)號碼</div>
                                <v-text-field v-model="companyBenefitsForm.ReceiptNumber"
                                              density="compact"
                                              variant="outlined"
                                              hide-details="auto"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="font-weight-medium">附註說明</div>
                                <v-text-field v-model="companyBenefitsForm.Memo"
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
                <v-btn color="secondary" variant="flat" size="large" :loading="loading" @click="save">儲存</v-btn>
                <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>


<script setup lang="ts">
    import { ref, watch } from 'vue';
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
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: boolean],
        'result': [val: boolean],
    }>();


    const formTitle = ref('');
    const rules = ref(RULES);
    const dialogVisible = ref(false);
    const loading = ref(false);
    const companyBenefitsFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const companyBenefitsForm = ref<CompanyBenefits>({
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


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = '新增收入';
            companyBenefitsForm.value = newVal;
            companyBenefitsForm.value.IEDate = formatDateToString(newVal.IEDate, { pattern: 'YYYY-MM-DD' });
        }
    });

    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = "編輯收入";
            companyBenefitsForm.value = newVal;
            companyBenefitsForm.value.IEDate = formatDateToString(newVal.IEDate, { pattern: 'YYYY-MM-DD' });
        }
    });


    const save = () => {
        if (companyBenefitsForm.value?.Id === 0) {
            addData();
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const { valid } = await companyBenefitsFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/CompanyBenefits';
        const data = companyBenefitsForm.value;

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
            console.error('Network Error:', error.message || error);
            confirmResult(false);
        }

        loading.value = false;
    };

    const updateData = async () => {
        const { valid } = await companyBenefitsFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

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

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>