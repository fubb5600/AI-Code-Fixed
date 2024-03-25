<template>
    <v-card class="custom-outlined-card mt-5">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="feeApplyApprovalData"
                      item-value="Id"
                      :sort-by="[{ key: 'PaymentDate', order: 'desc' }]"
                      return-object
                      show-select>
            <template v-slot:item.CreateDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.PaymentDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.ApprovalStatus="{ item }">
                <td><v-btn v-permission="[32]" :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item,'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="editApproval(item, 'approvalStatus')"></v-btn></td>
            </template>
            <template v-slot:item.PaymentStatus="{ item }">
                <td><v-btn v-permission="[33]" :class="{'bg-secondary': bindApproval2(item, 'style', 'PaymentStatus') === true}" style="word-break: keep-all;" v-html="bindApproval2(item, 'text', 'PaymentStatus')" @click="editApproval(item, 'paymentStatus')"></v-btn></td>
            </template>
            <template v-slot:item.Action="{ item }">
                <div>
                    <v-icon v-permission="[29]" color="primary" @click="editFeeApply(item)">mdi-lead-pencil</v-icon>
                    <v-icon v-permission="[29]" color="primary" @click="detailFeeApply(item)">mdi-file-multiple</v-icon>
                    <v-icon v-permission="[32]" color="primary" @click="deleteFeeApplyApproval(item.Id)">mdi-delete</v-icon>
                </div>
            </template>
        </v-data-table>
    </v-card>

    <FeeApplyDetailDialog v-model="feeApplyDetailDialog.visible" :detail="feeApplyDetailDialog.detail" :title="feeApplyDetailDialog.feeApplyName" />
    <FeeApplyEditDialog v-model="feeApplyEditDialog.visible" @result="feeApplyEditDialogResult" :edit="feeApplyEditDialog.edit" :title="feeApplyEditDialog.feeApplyName" />
    <ApprovalDialog v-model="approvalDialog.visible" @result="approvalDialogResult" :title="approvalDialog.title" :content="approvalDialog.content" :kind="approvalDialog.kind" :func="approvalDialog.func" :param="approvalDialog.id" />
</template>


<script setup lang="ts">
    import { ref, watch, computed, defineProps } from 'vue';
    import { type FeeApplyApproval } from '@/types/apiInterface';
    import { type FeeApplyEditDialogConfig, type ApprovalDialogConfig,type FeeApplyDetailDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { useStore } from 'vuex';

    import ApprovalDialog from '@/components/ApprovalDialog.vue';
    import FeeApplyEditDialog from '@/components/main/fee/FeeApplyEditDialog.vue';
    import FeeApplyDetailDialog from '@/components/main/fee/FeeApplyDetailDialog.vue';
    
    const store = useStore();

    const props = defineProps({
        data: {
            type: Object as () => FeeApplyApproval[] | null,
            required: true,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
        'select': [val: Number],
        'delete': [val: Number]
    }>();

    const isDisabled = ref(false);
    const actionMode = ref('');
    const selected = ref([]);
    const feeApplyApprovalData = ref<FeeApplyApproval[] | null>([]);
    const headers = ref([
        { title: '申請人', key: 'FeeApply[0].UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '請款類別', key: 'FeeApply[0].PaymentType.TypeName' },
        { title: '請款金額', key: 'Total' },
        { title: '指定撥款日(專案)', key: 'PaymentDate' },
        { title: '請款日期', key: 'CreateDate' },
        { title: '申請事由', key: 'FeeApplyName' },
        { title: '簽核狀態', key: 'ApprovalStatus', sortable: false },
        { title: '撥款狀態', key: 'PaymentStatus', sortable: false },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
    const feeApplyEditDialog = ref<FeeApplyEditDialogConfig>({
        visible: false,
        edit: null,
        feeApplyName:''
    });
    const feeApplyDetailDialog = ref<FeeApplyDetailDialogConfig>({
        visible: false,
        detail: null,
        feeApplyName: ''
    });
    const approvalDialog = ref<ApprovalDialogConfig>({
        visible: false,
        id: 0,
        title: '',
        content: '',
        kind: '',
        func: ''
    });


    watch(() => props.data, (newVal) => {
        if (newVal) {
            feeApplyApprovalData.value = newVal;
        }
    });

    watch(() => selected.value, (newVal: any) => {
        emit('select', newVal);
    });

    const role = computed(() => {
        return Number(store.state.Role);
    });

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
        feeApplyEditDialog.value.edit = item.FeeApply;
        feeApplyEditDialog.value.feeApplyName = item.FeeApplyName;
        feeApplyEditDialog.value.visible = true;
    };

    const detailFeeApply = (item: FeeApplyApproval) => {
        actionMode.value = '檢視';
        feeApplyDetailDialog.value.detail = item.FeeApply;
        feeApplyDetailDialog.value.feeApplyName = item.FeeApplyName;
        feeApplyDetailDialog.value.visible = true;
    };

    const deleteFeeApplyApproval = (Id: number) => {
        emit('delete', Id);
    };

    const feeApplyTableDialogResult = (isSuccess: boolean) => {
        if (isSuccess) {
            confirmResult(true);
        }
        else {
            confirmResult(false);
        }
    };

    const approvalDialogResult = (isSuccess: boolean) => {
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