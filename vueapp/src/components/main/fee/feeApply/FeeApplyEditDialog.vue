<template>
    <v-dialog v-model="dialogVisible" max-width="1000px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>


            <v-window v-model="step">

                <!--費用歸屬-->
                <v-window-item :value="1">
                    <v-card-text>
                        <span class="text-h5 font-weight-regular">費用歸屬</span>

                        <div class="font-weight-medium mt-5">請選擇請款類別</div>
                        <v-select v-model="feeApplyForm.PaymentTypeId"
                                  :rules="rules.required"
                                  :items="paymentItems"
                                  item-title="text"
                                  item-value="value"
                                  density="compact"
                                  variant="outlined"></v-select>
                    </v-card-text>
                </v-window-item>

                <!--新增費用科目-->
                <v-window-item :value="2">
                    <v-card-text>
                        <v-tooltip location="end">
                            <template v-slot:activator="{ props }">
                                <v-btn color="customColor" variant="flat" v-bind="props" prepend-icon="mdi-plus" @click="addItem">
                                    新增費用
                                </v-btn>
                            </template>
                            新增在同一個專案或管銷
                        </v-tooltip>

                        <v-card class="custom-outlined-card mt-4" variant="outlined">
                            <v-card-title class="d-flex align-center ma-2">
                                <span>代墊及付款</span>
                            </v-card-title>

                            <div class="content-box mt-3 bg-white" v-show="feeApplyData.length === 0 && !show"></div>

                            <!--新增費用dialog-->
                            <v-card-item>
                                <FeeApplyFormDialog v-model="feeApplyFormDialog.visible" @result="feeApplyFormDialogResult" :add="feeApplyFormDialog.add" />
                            </v-card-item>


                            <!--費用表格-->
                            <v-card-item v-if="feeApplyData.length > 0">
                                <FeeApplyTable :param="feeApplyTable.edit" />
                            </v-card-item>

                            <!--總計-->
                            <v-card-title class="d-flex align-center content-box2">
                                <span class="text-h6 font-weight-bold ">總計</span>
                                <v-spacer></v-spacer>
                                <span class="text-h6 font-weight-regular mr-8">TWD</span>
                                <span class="text-h5 font-weight-medium mr-6">{{ getTotal() }}</span>
                            </v-card-title>
                        </v-card>
                    </v-card-text>
                </v-window-item>

                <v-window-item :value="3">
                    <v-form ref="feeApplyApprovalFormRef">
                        <v-card-text>
                            <span class="text-h5 font-weight-regular">請款事由</span>
                            <div v-if="feeApplyForm.PaymentTypeId == 2">
                                <v-row class="mt-5">
                                    <v-col cols="6">
                                        <div class="font-weight-medium">請選擇專案名稱</div>
                                        <v-select v-model="projectId"
                                                  :items="projectItems"
                                                  item-text="title"
                                                  item-value="value"
                                                  density="compact"
                                                  variant="outlined"
                                                  hide-details="auto"></v-select>

                                        <v-btn class="mt-5" color="primary" variant="flat" @click="addProject">建立專案名稱</v-btn>
                                    </v-col>
                                    <v-col cols="6">
                                        <div class="font-weight-medium">指定撥款日期</div>
                                        <v-text-field v-model="feeApplyApprovalForm.PaymentDate"
                                                      density="compact"
                                                      variant="outlined"
                                                      type="date"
                                                      hide-details="auto"
                                                      clearable></v-text-field>
                                    </v-col>
                                </v-row>
                            </div>
                            <div v-else>
                                <div class="font-weight-medium mt-5">填入申請名稱或其他說明</div>
                                <v-text-field v-model="feeApplyApprovalForm.FeeApplyName"
                                              density="compact"
                                              variant="outlined"
                                              clearable></v-text-field>
                            </div>
                        </v-card-text>
                    </v-form>
                </v-window-item>
            </v-window>

            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="customColor" variant="flat" size="large" v-if="step < 2" @click="nextStep">下一步，建立費用項目</v-btn>
                <v-btn color="customColor" variant="flat" size="large" v-if="step > 1" @click="step--">上一步</v-btn>
                <v-btn color="grey-lighten-2" variant="flat" size="large" v-if="step == 2" @click="step++" :loading="loading">下一步，填寫事由</v-btn>
                <v-btn color="grey-lighten-2" variant="flat" size="large" v-if="step > 2" @click="addFeeApplyApproval" :loading="loading">送審</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>


    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
</template>

<script setup lang="ts">
    import { ref, onMounted, watch, defineProps, defineEmits } from 'vue';
    import { get, post, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type FeeApplyViewModel, type FeeApply, type PaymentType, type FeeApplyApprovalViewModel } from '@/types/apiInterface';
    import { type FeeApplyTableConfig, type FeeApplyFormDialogConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';

    import FeeApplyTable from '@/components/main/fee/FeeApplyTable.vue';
    import FeeApplyFormDialog from '@/components/main/fee/FeeApplyFormDialog.vue';
    import MessageDialog from '@/components/MessageDialog.vue';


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
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    };

    const actionMode = ref('');
    const step = ref(1);
    const show = ref(false);
    const formTitle = ref('');
    const projectName = ref('');
    const feeApplyFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const feeApplyApprovalFormRef = ref<HTMLFormElement | null>(null);
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const feeApplyData = ref<FeeApply[] | null>([]);
    const paymentItems = ref<SelectedOption[]>([]);
    const projectItems = ref<SelectedOption[]>([]);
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
        InvoiceId: []
    });
    const defaultData = ref<FeeApplyViewModel>({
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
    const feeApplyTable = ref<FeeApplyTableConfig>({
        visible: false,
        edit: null
    });
    const feeApplyFormDialog = ref<FeeApplyFormDialogConfig>({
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


    onMounted(async () => {
        await getPaymentType();
        await searchItem();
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

    const searchItem = async () => {
        const url = '/api/Main/FeeApply/GetUnApproval';

        try {
            const response: ApiResponse<FeeApply[]> = await get<FeeApply[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                feeApplyData.value = data || [];
                feeApplyTable.value.edit = feeApplyData.value;
            } else {
                feeApplyData.value = [];
            }
        } catch (error: any) {
            confirmResult(false);
        }
    };

    const addItem = () => {
        actionMode.value = '新增';
        feeApplyFormDialog.value.add = Object.assign({}, defaultData.value);
        feeApplyFormDialog.value.add = { ...defaultData.value, PaymentTypeId: feeApplyForm.value.PaymentTypeId };
        feeApplyFormDialog.value.visible = true;
    };

    const addFeeApplyApproval = async () => {
        const { valid } = await feeApplyApprovalFormRef.value?.validate();
        if (!valid) return;

        if (feeApplyData.value == null) {
            return;
        }

        const involiceList = feeApplyData.value.map(item => item.Id);

        const url = '/api/Main/FeeApplyApproval';
        const data = {
            ...feeApplyApprovalForm.value,
            PaymentDate: feeApplyApprovalForm.value.PaymentDate == '' ? null : feeApplyApprovalForm.value.PaymentDate,
            ApprovalDate: feeApplyApprovalForm.value.PaymentDate == '' ? null : feeApplyApprovalForm.value.PaymentDate,
            InvoiceId: involiceList
        };

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                await searchItem();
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

    const addProject = async () => {
        const { valid } = await feeApplyFormRef.value?.validate();
        if (!valid) return;

        const url = '/api/Main/FeeApply';
        const data = feeApplyForm.value;

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                searchItem();

                feeApplyForm.value = Object.assign({}, defaultData.value);

                show.value = false;

                confirmResultTemp(true);
            }
            else {
                confirmResultTemp(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const getTotal = () => {
        const totalAmount = feeApplyData.value?.reduce((acc, current) => acc + current.Price, 0);
        if (totalAmount) {
            feeApplyApprovalForm.value.Total = totalAmount;
        }
        return totalAmount;
    }

    const nextStep = () => {
        if (feeApplyForm.value.PaymentTypeId > 0) {
            step.value++;
        }
        else {
            const { valid } = feeApplyFormRef.value?.validate();
            if (!valid) return;
        }
    };

    const feeApplyFormDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const confirmResultTemp = (bool: boolean) => {
        emit('result', bool);
    };

    const closeDialog = () => {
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


<style scoped>
    .content-box {
        border-radius: .95rem;
        border: 1px dashed #ccc;
        padding: 40px;
        margin: 20px;
    }

    .content-box2 {
        border-radius: .95rem;
        border: none;
        padding: 13px;
        margin: 20px;
        background: #dfe0e1 !important;
    }
</style>