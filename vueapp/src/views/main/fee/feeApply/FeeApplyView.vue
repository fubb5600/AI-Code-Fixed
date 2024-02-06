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
            <div class="d-flex flex-wrap gap-2 mt-5">
                <v-btn prepend-icon="mdi-magnify" color="primary" @click="searchItem" :loading="loading">
                    查詢
                </v-btn>
                <v-btn prepend-icon="mdi-plus" color="secondary" @click="addFeeApply">
                    新增費用項目
                </v-btn>
                <v-btn prepend-icon="mdi-export-variant" color="secondary" @click="">
                    匯出
                </v-btn>
            </div>

            <v-card class="custom-outlined-card mt-8" variant="outlined">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="feeApplyData"
                              item-value="Id"
                              :sort-by="[{ key: 'CreateDate', order: 'desc' }]">
                    <template v-slot:item.CreateDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.FeeApplyApproval.ApprovalStatus="{ item }">
                        <td><v-btn :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item,'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="setApproval(item, 'approvalStatus')"></v-btn></td>
                    </template>
                    <template v-slot:item.FeeApplyApproval.PaymentStatus="{ item }">
                        <td><v-btn :class="{'bg-secondary': bindApproval2(item, 'style', 'PaymentStatus') === true}" style="word-break: keep-all;" v-html="bindApproval2(item, 'text', 'PaymentStatus')" @click="setApproval(item, 'paymentStatus')"></v-btn></td>
                    </template>
                </v-data-table>
            </v-card>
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
    import { type FeeApply, type FeeApplyViewModel, type DeleteViewModel,type PaymentType,type FeeApplyQueryViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import FeeApplyEditDialog from '@/components/main/fee/feeApply/FeeApplyEditDialog.vue';

    interface SelectedOption {
    text: string;
    value: number | null;
};

    const actionMode = ref('');
    const keywords = ref('');
    const DateS = ref('');
    const DateE = ref('');
    const PaymentTypeId = ref(0);
    const show = ref(false);
    const paymentItems = ref<SelectedOption[]>([]);
    const feeApplyData = ref<FeeApply[] | null>([]);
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
    const headers = ref([
        { title: '申請人', key: 'UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '請款類別', key: 'PaymentType.TypeName' },
        { title: '請款金額', key: 'Price' },
        { title: '申請事由', key: 'FeeApplyApproval.FeeApplyName' },
        { title: '請款日期', key: 'CreateDate' },
        { title: '指定撥款日', key: 'FeeApplyApproval.PaymentDate' },
        { title: '簽核狀態', key: 'FeeApplyApproval.ApprovalStatus', sortable: false },
        { title: '撥款狀態', key: 'FeeApplyApproval.PaymentStatus', sortable: false }
    ]);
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
        const url = '/api/Main/FeeApply';
        const param :FeeApplyQueryViewModel= {
            DateS: DateS.value,
            DateE: DateE.value,
            PaymentTypeId:PaymentTypeId.value
        }

        try {
            const response: ApiResponse<FeeApply[]> = await get<FeeApply[]>(url,param);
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

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/FeeApply';
        const data: DeleteViewModel = {
            Id: Id
        }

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

    const searchResult = async (condition: any) => {
        if (condition) {
            searchCard.value = condition;
        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const feeApplyDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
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
