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
                <v-col cols="3">
                    <div class="font-weight-bold">請款類別</div>
                    <v-select v-model="PaymentTypeId"
                              :items="paymentItems"
                              item-title="text"
                              item-value="value"
                              density="compact"
                              variant="outlined"></v-select>
                </v-col>
            </v-row>
            <div class="d-flex align-center gap-2 mt-5">
                <v-btn prepend-icon="mdi-magnify" color="primary" @click="searchItem" :loading="loading">
                    查詢
                </v-btn>
                <v-btn prepend-icon="mdi-plus" color="secondary" @click="addFeeApply">
                    新增費用項目
                </v-btn>
                <v-btn prepend-icon="mdi-export-variant" color="secondary" @click="">
                    匯出
                </v-btn>


                <v-spacer></v-spacer>
                <div v-if="selected.length > 0">
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiFeeApply(selected)">
                        刪除
                    </v-btn>
                </div>
            </div>

            <div>
                <v-tabs v-model="tab" color="secondary" align-tabs="start" stacked class="mt-8">
                    <v-tab :value="1">費用申請審核(管理者)</v-tab>
                    <v-tab :value="2">費用申請</v-tab>
                    <v-tab :value="3">統計表</v-tab>
                </v-tabs>
                <v-window v-model="tab">
                    <v-window-item :value="1">
                        <v-container fluid>
                            <FeeApplyMasterCard :data="feeApplyApprovalData" @select="selectedMasterResult" @result="commonResult"  />
                        </v-container>
                    </v-window-item>
                    <v-window-item :value="2">
                        <v-container fluid>
                            <FeeApplyCard :data="feeApplyApprovalData2" @select="selectedResult" @delete="deleteResult" @result="commonResult" />
                        </v-container>
                    </v-window-item>
                    <v-window-item :value="3">
                        <v-container fluid>
                            <StatisticsCard />
                        </v-container>
                    </v-window-item>
                </v-window>
            </div>
        </v-card-item>


        <FeeApplyEditDialog v-model="feeApplyEditDialog.visible" @result="feeApplyDialogResult" :add="feeApplyEditDialog.add" :edit="feeApplyEditDialog.edit" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type FeeApplyEditDialogConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { type FeeApply, type FeeApplyViewModel, type FeeApplyApproval, type DeleteViewModel, type PaymentType, type FeeApplyQueryViewModel } from '@/types/apiInterface';

    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import FeeApplyMasterCard from '@/views/main/fee/feeTabsComponents/FeeApplyMasterCard.vue';
    import FeeApplyCard from '@/views/main/fee/feeTabsComponents/FeeApplyCard.vue';
    import StatisticsCard from '@/views/main/field/fieldTabsComponents/StatisticsCard.vue';
    import FeeApplyEditDialog from '@/components/main/fee/FeeApplyEditDialog.vue';

    interface SelectedOption {
        text: string;
        value: number | null;
    };

    const selected = ref([]);
    const actionMode = ref('');
    const isMaster = ref(false);
    const tab = ref(null);
    const show = ref(false);
    const DateS = ref('');
    const DateE = ref('');
    const PaymentTypeId = ref(0);
    const paymentItems = ref<SelectedOption[]>([]);
    const feeApplyData = ref<FeeApply[] | null>([]);
    const feeApplyApprovalData2 = ref<FeeApplyApproval[] | null>([]);
    const feeApplyApprovalData = ref<FeeApplyApproval[] | null>([]);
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
    const feeApplyEditDialog = ref<FeeApplyEditDialogConfig>({
        visible: false,
        add: null,
        edit: null,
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


    onMounted(async () => {
        await searchItem();
        await searchApprovalItem();
        await getPaymentType();
    });

    const searchItem = async () => {
        const url = '/api/Main/FeeApply';
        const param: FeeApplyQueryViewModel = {
            DateS: DateS.value,
            DateE: DateE.value,
            PaymentTypeId: PaymentTypeId.value
        }

        try {
            const response: ApiResponse<FeeApply[]> = await get<FeeApply[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                feeApplyData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const searchApprovalItem = async () => {
        const url = '/api/Main/FeeApplyApproval';

        try {
            const response: ApiResponse<FeeApplyApproval[]> = await get<FeeApplyApproval[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                feeApplyApprovalData.value = data || [];
                feeApplyApprovalData2.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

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

    const deleteData = async (Id: number[]) => {
        let url = ''
        if (isMaster) {
            url = '/api/Main/FeeApplyApproval';
        }
        else {
            url = '/api/Main/FeeApply';
        }

        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
                await searchApprovalItem();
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

    const addFeeApply = () => {
        actionMode.value = '新增';
        feeApplyEditDialog.value.add = Object.assign({}, defaultData.value);
        feeApplyEditDialog.value.visible = true;
    };

    const editFeeApply = (fee: FeeApply) => {
        actionMode.value = '更新';
        feeApplyEditDialog.value.edit = fee;
        feeApplyEditDialog.value.visible = true;
    };

    const deleteFeeApply = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiFeeApply = (selected: FeeApply[]) => {
        if (selected.length > 0) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = selected.map(i => i.Id);
            deleteDialog.value.visible = true;
        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const deleteResult = async (Id: number) => {
        // From FeeApplyCard
        if (Id) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = [Id];
            deleteDialog.value.visible = true;
        }
    };

    const feeApplyDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            await searchApprovalItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const commonResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            await searchApprovalItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const bindApproval = (item: any, func: any) => {
        let Status;
        Status = item.FeeApplyApproval.ApprovalStatus;

        let isFinish;
        if (Status == true) {
            isFinish = true;
        }
        else if (Status == false) {
            isFinish = false;
        }


        switch (func) {
            case 'style':
                return isFinish;
                break;

            case 'text':
                if (Status == true) {
                    return '通過';
                }
                else if (Status == false) {
                    return '退件';
                }
                else {
                    return '審核';
                }
                break;

            default:
        }
    };

    const bindApproval2 = (item: any, func: any) => {
        let Status;
        Status = item.FeeApplyApproval.PaymentStatus;

        let isFinish;
        if (Status == true) {
            isFinish = true;
        }
        else if (Status == false) {
            isFinish = false;
        }


        switch (func) {
            case 'style':
                return isFinish;
                break;

            case 'text':
                if (Status == true) {
                    return '已撥款';
                }
                else if (Status == false) {
                    return '';
                }
                else {
                    return '撥款';
                }
                break;

            default:
        }
    };

    const selectedResult = async (select: any) => {
        selected.value = select;
        isMaster.value = false;
    };

    const selectedMasterResult = async (select: any) => {
        selected.value = select;
        isMaster.value = true;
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
