<template>
    <v-card class="custom-outlined-card mt-5">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="props.data"
                      item-value="Id"
                      :sort-by="[{ key: 'PaymentDate', order: 'desc' }]">
            <template v-slot:item.CreateDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.PaymentDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.ApprovalStatus="{ item }">
                <td><v-btn :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item,'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="setApproval(item, 'approvalStatus')"></v-btn></td>
            </template>
            <template v-slot:item.PaymentStatus="{ item }">
                <td><v-btn :class="{'bg-secondary': bindApproval2(item, 'style', 'PaymentStatus') === true}" style="word-break: keep-all;" v-html="bindApproval2(item, 'text', 'PaymentStatus')" @click="setApproval(item, 'paymentStatus')"></v-btn></td>
            </template>
            <template v-slot:item.Action="{ item }">
                <v-icon color="primary" @click="editFeeApply(item)">mdi-lead-pencil</v-icon>
                <v-icon color="primary" @click="deleteFeeApply(item.Id)">mdi-delete</v-icon>
            </template>
        </v-data-table>
    </v-card>

    <FeeApplyTableDialog v-model="feeApplyTableDialog.visible" @result="feeApplyTableDialogResult" :edit="feeApplyTableDialog.edit" :title="feeApplyTableDialog.feeApplyName" />
</template>


<script setup lang="ts">
    import { ref, watch, defineProps } from 'vue';
    import { type FeeApplyTableConfig } from '@/types/vueInterface';
    import { type FeeApply, type FeeApplyApproval } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import FeeApplyEditDialog from '@/components/main/fee/FeeApplyEditDialog.vue';
    import FeeApplyTableDialog from '@/components/main/fee/FeeApplyTableDialog.vue';

    const props = defineProps({
        data: {
            type: Object as () => FeeApplyApproval[] | null,
            required: true
        }
    });


    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
        'select': [val: Number],
        'delete': [val: Number]
    }>();

    const actionMode = ref('');
    const selected = ref([]);
    const feeApplyApprovalData = ref<FeeApplyApproval[] | null>([]);
    const feeApplyData = ref<FeeApply[] | null>([]);
    const headers = ref([
        { title: '申請人', key: 'FeeApply[0].UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '請款類別', key: 'FeeApply[0].PaymentType.TypeName' },
        { title: '請款金額', key: 'Total' },
        { title: '申請事由', key: 'FeeApplyName' },
        { title: '請款日期', key: 'CreateDate' },
        { title: '指定撥款日', key: 'PaymentDate' },
        { title: '簽核狀態', key: 'ApprovalStatus', sortable: false },
        { title: '撥款狀態', key: 'PaymentStatus', sortable: false },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
    const feeApplyTableDialog = ref<FeeApplyTableConfig>({
        visible: false,
        edit: null,
        feeApplyName: ''
    });

    watch(() => props.data, (newVal) => {
        if (newVal) {
            feeApplyApprovalData.value = newVal;
        }
    });

    watch(() => selected.value, (newVal: any) => {
        emit('select', newVal);
    });


    const editFeeApply = (item: FeeApplyApproval) => {
        actionMode.value = '更新';
        feeApplyTableDialog.value.edit = item.FeeApply;
        feeApplyTableDialog.value.feeApplyName = item.FeeApplyName;
        feeApplyTableDialog.value.visible = true;
    };

    const deleteFeeApply = (Id: number) => {
        emit('delete', Id);
    };

    const feeApplyDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            confirmResult(true);
        }
        else {
            confirmResult(false);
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

    const feeApplyTableDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            confirmResult(true);
        }
        else {
            confirmResult(false);
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
    };
</script>