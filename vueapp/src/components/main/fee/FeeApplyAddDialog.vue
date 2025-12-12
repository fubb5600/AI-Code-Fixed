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
                <v-stepper v-model="step" flat>
                    <v-stepper-header color="secondary">
                        <v-stepper-item title="費用歸屬" :value="1" color="secondary" :complete="step > 1" />
                        <v-divider></v-divider>
                        <v-stepper-item title="建立費用項目" :value="2" color="secondary" />
                        <v-divider></v-divider>
                        <v-stepper-item title="送審申請" :value="3" color="secondary" />
                    </v-stepper-header>
                    <v-divider></v-divider>
                    <v-stepper-window>
                        <v-stepper-window-item :value="1">
                            <v-container>
                                <v-form ref="feeApplyFormRef">
                                    <span class="text-h5 font-weight-regular">費用歸屬</span>

                                    <div class="font-weight-medium mt-5">請選擇請款類別</div>
                                    <v-select v-model="feeApplyForm.PaymentTypeId"
                                              :rules="rules.required"
                                              :items="paymentItems"
                                              item-title="text"
                                              item-value="value"
                                              density="compact"
                                              variant="outlined"></v-select>
                                </v-form>
                            </v-container>
                        </v-stepper-window-item>
                        <v-stepper-window-item :value="2">
                            <v-container>
                                <v-tooltip location="end">
                                    <template v-slot:activator="{ props }">
                                        <v-btn color="secondary" variant="flat" v-bind="props" prepend-icon="mdi-plus" @click="addFeeApply">
                                            新增費用
                                        </v-btn>
                                    </template>
                                    新增在同一個專案或管銷
                                </v-tooltip>

                                <v-card class="custom-outlined-card mt-8" variant="outlined">
                                    <v-card-title class="d-flex align-center ma-2">
                                        <span>代墊及付款</span>
                                    </v-card-title>
                                    <div class="content-box mt-3 bg-white" v-show="feeApplyData.length === 0 && !show"></div>

                                    <!--費用表格-->
                                    <v-card-item v-if="feeApplyData.length > 0">
                                        <FeeApplyTable :data="feeApplyData" :func="true" @checkApproval="addFeeApplyData" @delete="deleteResult" @edit="editResult" @result="feeApplyFormDialogResult" />
                                    </v-card-item>


                                    <!-- 提示訊息顯示 -->
                                    <v-alert v-if="showAlert"
                                             type="error"
                                             dismissible
                                             @input="showAlert = false">
                                        請選擇至少一筆資料！
                                    </v-alert>

                                    <!--總計-->
                                    <v-card-title class="d-flex align-center content-box2">
                                        <span class="text-h6 font-weight-bold ">總計</span>
                                        <v-spacer></v-spacer>
                                        <span class="text-h6 font-weight-regular mr-8">TWD</span>
                                        <span class="text-h5 font-weight-medium mr-6">{{ CurrentAmount }}</span>
                                    </v-card-title>
                                </v-card>
                            </v-container>
                        </v-stepper-window-item>
                        <v-stepper-window-item :value="3">
                            <v-container>
                                <v-form ref="feeApplyApprovalFormRef">
                                    <span class="text-h5 font-weight-regular">請款事由</span>
                                    <v-row class="mt-5">
                                        <v-col cols="6">
                                            <div class="font-weight-medium">填入申請名稱或其他說明</div>
                                            <v-text-field v-model="feeApplyApprovalForm.FeeApplyName"
                                                          :rules="rules.required"
                                                          density="compact"
                                                          variant="outlined"
                                                          hide-details="auto"
                                                          clearable></v-text-field>
                                        </v-col>
                                        <v-col cols="6">
                                            <div class="font-weight-medium">指定撥款日期</div>
                                            <v-text-field v-model="feeApplyApprovalForm.PaymentDate"
                                                          :rules="rules.required"
                                                          density="compact"
                                                          variant="outlined"
                                                          type="date"
                                                          hide-details="auto"
                                                          clearable></v-text-field>
                                        </v-col>
                                    </v-row>

                                    <!-- 僅當請款類別為「專案成本」時顯示並要求選擇專案 -->
                                    <v-row v-if="feeApplyForm.PaymentTypeId == 2" class="mt-2">
                                        <v-col cols="12">
                                            <div class="font-weight-medium">請選擇專案名稱</div>
                                            <v-select v-model="feeApplyApprovalForm.ProjectManagementId"
                                                      :items="projectItems"
                                                      item-title="text"
                                                      item-value="value"
                                                      density="compact"
                                                      variant="outlined"
                                                      hide-details="auto"></v-select>
                                            <v-btn class="mt-5" color="primary" variant="flat" @click="addProjectManagement">建立專案名稱</v-btn>
                                        </v-col>
                                    </v-row>
                                </v-form>
                            </v-container>
                        </v-stepper-window-item>
                    </v-stepper-window>
                </v-stepper>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="flat" size="large" v-if="step < 2" @click="nextStep">下一步</v-btn>
                <v-btn color="secondary" variant="flat" size="large" v-if="step > 1" @click="step--">上一步</v-btn>
                <v-btn color="grey-lighten-2" variant="flat" size="large" v-if="step == 2" @click="handleNextStep" :loading="loading">下一步，填寫事由</v-btn>
                <v-btn color="grey-lighten-2" variant="flat" size="large" v-if="step > 2" @click="addFeeApplyApproval" :loading="loading">送審</v-btn>



            </v-card-actions>
        </v-card>
    </v-dialog>


    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    <FeeApplyFormDialog v-model="feeApplyFormDialog.visible" @result="feeApplyFormDialogResult" :add="feeApplyFormDialog.add" />
    <ProjectManagementEditDialog v-model="projectManagementEditDialog.visible" @result="projectManagementDialogResult" :add="projectManagementEditDialog.add" :edit="projectManagementEditDialog.edit" />
    <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
</template>

<script setup lang="ts">
    import { ref, onMounted, watch, computed } from 'vue';
    import { get, post, del, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type FeeApplyViewModel, type FeeApply, type PaymentType, type ProjectManagement, type FeeApplyApprovalViewModel } from '@/types/apiInterface';
    import { type FeeApplyEditDialogConfig, type FeeApplyFormDialogConfig, type MessageDialogConfig, type DeleteDialogConfig, type ProjectManagementEditDialogConfig } from '@/types/vueInterface';
    import { useStore } from 'vuex';

    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import FeeApplyTable from '@/components/main/fee/FeeApplyTable.vue';
    import FeeApplyFormDialog from '@/components/main/fee/FeeApplyFormDialog.vue';
    import ProjectManagementEditDialog from '@/components/main/system/ProjectManagementEditDialog.vue';

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => FeeApplyViewModel | null,
            default: null,
        }
    });


    const showAlert = ref(false);
    const store = useStore();
    const currentUserId = computed(() => {
        const fromStore = Number((store as any)?.state?.UserData?.Id) || 0;
        if (fromStore) return fromStore;
        try {
            const raw = localStorage.getItem('userData');
            if (raw) {
                const obj = JSON.parse(raw);
                return Number(obj?.Id) || 0;
            }
        } catch {}
        return 0;
    });
    const CurrentAmount = ref(0);

    const handleNextStep = () => {
        if (involiceList.value.length > 0) {
            step.value++;
        } else {
            showAlert.value = true;
        }
    };

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const actionMode = ref('');
    const formTitle = ref('');
    const step = ref(1);
    const involiceList = ref<number[]>([]);
    const delFeeApply = ref<[number, number] | null>(null);
    const show = ref(false);
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const feeApplyFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const feeApplyApprovalFormRef = ref<HTMLFormElement | null>(null);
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
    const feeApplyApprovalForm = ref<FeeApplyApprovalViewModel>({
        Id: 0,
        FeeApplyName: '',
        Total: 0,
        ApprovalStatus: false,
        ApprovalDate: '',
        ApprovalContent: '',
        PaymentStatus: false,
        PaymentDate: '',
        ProjectManagementId: 0,
        InvoiceId: []
    });
    const projectData = ref<ProjectManagement>({
        Id: 0,
        ProjectName: '',
        Memo: '',
        UserInfoId: 0
    });
    const feeApplyEditDialog = ref<FeeApplyEditDialogConfig>({
        visible: false,
        edit: null,
        feeApplyName:''
    });
    const feeApplyFormDialog = ref<FeeApplyFormDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const projectManagementEditDialog = ref<ProjectManagementEditDialogConfig>({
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

        if (!newVal) {
            // 當 dialog 關閉時，重置狀態
            step.value = 1; 
            CurrentAmount.value = 0;
            involiceList.value = [];
            delFeeApply.value = null;

            // 重置 feeApplyForm
            feeApplyForm.value.PaymentTypeId = 0;

            // 初始化 feeApplyApprovalForm
            feeApplyApprovalForm.value = {
                Id: 0,
                FeeApplyName: '',
                Total: 0,
                ApprovalStatus: false,
                ApprovalDate: '',
                ApprovalContent: '',
                PaymentStatus: false,
                PaymentDate: '',
                ProjectManagementId: 0,
                InvoiceId: []
            };
            console.log('Dialog 重置完成');
        }
    });

    watch(() => props.add, (newVal) => {
        formTitle.value = '新增費用項目';
    });

    onMounted(async () => {
        await getProject();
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

    const getProject = async () => {
        const url = '/api/Main/ProjectManagement';

        try {
            const response: ApiResponse<ProjectManagement[]> = await get<ProjectManagement[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.ProjectName,
                        value: item.Id,
                    }));
                    projectItems.value = [{ text: '請選擇', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const searchItem = async () => {
        const url = '/api/Main/FeeApply/GetUnApproval1';

        try {
            const response: ApiResponse<FeeApply[]> = await get<FeeApply[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                const uid = currentUserId.value;
                feeApplyData.value = (data || [])
                    .filter(i => i.UserInfoId === uid)
                    .filter(i => i.Type !== '福利金');
                feeApplyEditDialog.value.edit = feeApplyData.value;
            } else {
                feeApplyData.value = [];
            }
        } catch (error: any) {
            confirmResult(false);
        }
    };

    const addFeeApplyApproval = async () => {
        const { valid } = await feeApplyApprovalFormRef.value?.validate();
        if (!valid) return;

        if (involiceList.value == null || involiceList.value.length == 0) {
            return;
        }

        const url = '/api/Main/FeeApplyApproval';
        const data = {
            ...feeApplyApprovalForm.value,
            PaymentDate: feeApplyApprovalForm.value.PaymentDate == '' ? null : feeApplyApprovalForm.value.PaymentDate,
            ApprovalDate: feeApplyApprovalForm.value.PaymentDate == '' ? null : feeApplyApprovalForm.value.PaymentDate,
            ProjectManagementId: (feeApplyForm.value.PaymentTypeId == 2 && feeApplyApprovalForm.value.ProjectManagementId && feeApplyApprovalForm.value.ProjectManagementId > 0)
                ? feeApplyApprovalForm.value.ProjectManagementId
                : null,
            InvoiceId: involiceList.value
        };

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                openSuccessDialog('送審成功！');
                confirmResult(true);
            }
            else {
                openSuccessDialog('送審失敗！');
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const addFeeApplyData = (feeApply: FeeApply[]) => {
        if (feeApply.length > 0) {
            showAlert.value = false;
        }

        //紀錄勾選項目Id
        involiceList.value = feeApply.map(item => item.Id);

        //計算勾選項目總金額
        const checkedAmt = feeApply?.reduce((acc, current) => acc + (current.Price * current.Count), 0);
        setTotalAmount(checkedAmt);

        //不要把勾選項目指定回自己，會造成明細多筆資料僅剩有勾選資料
        //feeApplyData.value = feeApply;
    };

    const addFeeApply = () => {
        actionMode.value = '新增';
        feeApplyFormDialog.value.add = JSON.parse(JSON.stringify(defaultData.value)); // Object.assign({}, defaultData.value);
        feeApplyFormDialog.value.add = { ...defaultData.value, PaymentTypeId: feeApplyForm.value.PaymentTypeId };
        feeApplyFormDialog.value.visible = true;
    };    

    const addProjectManagement = () => {
        actionMode.value = '新增';
        projectManagementEditDialog.value.add = Object.assign({}, projectData.value);
        projectManagementEditDialog.value.visible = true;
    };

    const editResult = (fee: FeeApply) => {
        actionMode.value = '更新';
    };

    const deleteResult = async (fee: FeeApply) => {
        if (fee) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = [fee.Id];
            deleteDialog.value.visible = true;        

            //紀錄待確認刪除金額
            delFeeApply.value = null;
            delFeeApply.value = [fee.Id, fee.Count * fee.Price];

        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);

            //先確認存在勾選項目
            if (involiceList.value.some(i => i === Id[0])) {
                //確認刪除，將總金額扣除
                if (delFeeApply.value && delFeeApply.value[0] === Id[0]) {

                    const checkedAmt = CurrentAmount.value - delFeeApply.value[1];

                    //重新設定金額
                    setTotalAmount(checkedAmt);
                }
            }
        }
    };

    //設定總金額
    const setTotalAmount = (amt: number) => {
        //畫面顯示勾選項目總金額
        CurrentAmount.value = amt;
        //送審時紀錄總金額
        feeApplyApprovalForm.value.Total = amt;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/FeeApply';
        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
            }
            else {
                openErrorDialog(`${actionMode.value}失敗！`);
            }
        }
        catch (error: any) {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const feeApplyFormDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const projectManagementDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await getProject();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const getTotal = () => {
        const totalAmount = feeApplyData.value?.reduce((acc, current) => acc + (current.Price * current.Count), 0);
        if (totalAmount) {
            feeApplyApprovalForm.value.Total = totalAmount;
        }
        return totalAmount;
    }

    const nextStep = async () => {
        if (feeApplyForm.value.PaymentTypeId > 0) {
            step.value++;
        }
        else {
            const { valid } = feeApplyFormRef.value?.validate();
            if (!valid) return;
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
