<template>
    <v-card class="custom-outlined-card mt-5" variant="outlined">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="feeApplyApprovalData"
                      item-value="Id"
                      :sort-by="[{ key: 'CreateDate', order: 'desc' }]"
                      return-object
                      show-select>
            <template v-slot:item.CreateDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.PaymentDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.FeeApplyApproval.ApprovalStatus="{ item }">
                <td><v-btn :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item,'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="editApproval(item, 'approvalStatus')"></v-btn></td>
            </template>
            <template v-slot:item.FeeApplyApproval.PaymentStatus="{ item }">
                <td><v-btn :class="{'bg-secondary': bindApproval2(item, 'style', 'PaymentStatus') === true}" style="word-break: keep-all;" v-html="bindApproval2(item, 'text', 'PaymentStatus')" @click="editApproval(item, 'paymentStatus')"></v-btn></td>
            </template>
            <template v-slot:item.Action="{ item }">
                <v-icon color="primary" @click="editFeeApply(item)">mdi-lead-pencil</v-icon>
                <v-icon color="primary" @click="deleteFeeApplyApproval(item.Id)">mdi-delete</v-icon>
            </template>
        </v-data-table>
    </v-card>


    <FeeApplyTableDialog v-model="feeApplyTableDialog.visible" @result="feeApplyTableDialogResult" :edit="feeApplyTableDialog.edit" />
    <ApprovalDialog v-model="approvalDialog.visible" @result="approvalDialogResult" :title="approvalDialog.title" :content="approvalDialog.content" :kind="approvalDialog.kind" :func="approvalDialog.func" :param="approvalDialog.id" />
    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
</template>


<script setup lang="ts">
    import { ref, watch, onMounted, defineProps } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type FeeApplyApproval, type FeeApplyApprovalQueryViewModel } from '@/types/apiInterface';
    import { type FeeApplyTableConfig, type MessageDialogConfig, type DeleteDialogConfig, type ApprovalDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
  
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import ApprovalDialog from '@/components/ApprovalDialog.vue';
    import FeeApplyTableDialog from '@/components/main/fee/feeApplyApproval/FeeApplyTableDialog.vue';
    

    const props = defineProps({
        search: {
            type: Object as () => FeeApplyApprovalQueryViewModel | null,
            required: true,
        }
    });


    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
        'select': [val: Number],
        'delete': [val: number]
    }>();

    const actionMode = ref('');
    const selected = ref([]);
    const feeApplyApprovalData = ref<FeeApplyApproval[] | null>([]);
    const headers = ref([
        { title: '申請人', key: 'FeeApply[0].UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '請款類別', key: 'FeeApply[0].PaymentType.TypeName' },
        { title: '請款金額', key: 'Total' },
        { title: '指定撥款日(專案)', key: 'PaymentDate' },
        { title: '申請事由', key: 'FeeApplyName' },
        { title: '請款日期', key: 'CreateDate' },
        { title: '簽核狀態', key: 'FeeApplyApproval.ApprovalStatus', sortable: false },
        { title: '撥款狀態', key: 'FeeApplyApproval.PaymentStatus', sortable: false },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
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
    const searchData = ref<FeeApplyApprovalQueryViewModel>({
        DateS: null,
        DateE: null,
        ApprovalStatus: null,
        PaymentStatus: null,
        User: 0,
    });
    const feeApplyTableDialog = ref<FeeApplyTableConfig>({
        visible: false,
        edit: null
    });
    const approvalDialog = ref<ApprovalDialogConfig>({
        visible: false,
        id: 0,
        title: '',
        content: '',
        kind: '',
        func: ''
    });
    


    watch(() => selected.value, (newVal: any) => {
        emit('select', newVal);
    });

    watch(() => props.search, (newVal) => {
        if (newVal) {
            searchData.value = newVal;
            searchItem();
        }
    });



    onMounted(async () => {
        await searchItem();
    });

    const searchItem = async () => {
        const url = '/api/Main/FeeApplyApproval';
        const param: FeeApplyApprovalQueryViewModel = {
            DateS: searchData.value.DateS,
            DateE: searchData.value.DateE,
            ApprovalStatus: searchData.value.ApprovalStatus,
            PaymentStatus: searchData.value.PaymentStatus,
            User: searchData.value.User

        }

        try {
            const response: ApiResponse<FeeApplyApproval[]> = await get<FeeApplyApproval[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                feeApplyApprovalData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const bindApproval = (item: any, func: any) => {
        let Status;
        Status = item.ApprovalStatus;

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
        Status = item.PaymentStatus;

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

    const editApproval = (item: FeeApplyApproval, kind: string) => {
        approvalDialog.value.title = '申請事由：' + item.FeeApplyName;
        approvalDialog.value.func = 'FeeApply';
        approvalDialog.value.id = item.Id;
        approvalDialog.value.content = item.ApprovalContent;
        approvalDialog.value.kind = kind;
        approvalDialog.value.visible = true;
    };

    const editFeeApply = (item: FeeApplyApproval) => {
        actionMode.value = '更新';
        feeApplyTableDialog.value.edit = item.FeeApply;
        feeApplyTableDialog.value.visible = true;
    };

    const deleteFeeApplyApproval = (Id: number) => {
        emit('delete', Id);
    };

    const feeApplyTableDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            openSuccessDialog('更新成功！');
        }
        else {
            openErrorDialog('更新失敗！');
        }
    };

    const approvalDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            openSuccessDialog('儲存成功！');
        }
        else {
            openErrorDialog('儲存失敗！');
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