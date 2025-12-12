<template>
    <v-card class="custom-outlined-card mt-5">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="feeApplyApprovalData"
                      item-value="Id"
                      :sort-by="[{ key: 'CreateDate', order: 'desc' }]"
                      return-object
                      show-select
                      item-selectable="selectable">

            <template v-slot:item.CreateDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.PaymentDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.FeeType="{ item }">
                <td>{{ item.FeeApply && item.FeeApply.length > 0 ? item.FeeApply[0].Type : '' }}</td>
            </template>
            <template v-slot:item.ApprovalStatus="{ item }">
                <!--<td><v-btn v-permission="[32]" :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item,'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="editApproval(item, 'approvalStatus')"></v-btn></td>-->
                <td>
                    <div v-if="getRoleTemplate ()">
                        <span :class="{'text-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true,'text-error': bindApproval(item, 'style', 'ApprovalStatus') === false}">{{ bindApproval(item, 'text', 'ApprovalStatus') }}</span>
                    </div>
                    <div v-else>
                        <v-btn v-permission="[32]" :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item, 'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="item.ApprovalStatus=== null ? editApproval(item, 'approvalStatus') : null"></v-btn>
                    </div>
                </td>
            </template>
            <template v-slot:item.PaymentStatus="{ item }">
                <!--<td><v-btn v-permission="[33]" :class="{'bg-secondary': bindApproval2(item, 'style', 'PaymentStatus') === true}" style="word-break: keep-all;" v-html="bindApproval2(item, 'text', 'PaymentStatus')" @click="editApproval(item, 'paymentStatus')"></v-btn></td>-->
                <td>
                    <div v-if="getRoleTemplate ()">
                        <span :class="{'text-secondary': bindApproval2(item, 'style', 'PaymentStatus') === true,'text-error': bindApproval2(item, 'style', 'PaymentStatus') === false}">{{ bindApproval2(item, 'text', 'PaymentStatus') }}</span>
                    </div>
                    <div v-else>
                        <v-btn v-permission="[33]" :class="{'bg-secondary': bindApproval2(item, 'style', 'PaymentStatus') === true, 'bg-error': bindApproval2(item, 'style', 'PaymentStatus') === false}" style="word-break: keep-all;" v-html="bindApproval2(item, 'text', 'PaymentStatus')" @click="item.ApprovalStatus && item.PaymentStatus === null   ? editApproval(item, 'paymentStatus') : null"></v-btn>
                    </div>
                </td>
            </template>
            <template v-slot:item.Action="{ item }">
                <div>
                    <v-icon v-permission="[71]" color="primary" @click="detailFeeApply(item)">mdi-file-multiple</v-icon>
                    <v-icon v-permission="[29]" color="primary" @click="item.ApprovalStatus== null ? editFeeApply(item) : null">mdi-lead-pencil</v-icon>
                    <v-icon v-permission="[30]" color="primary" @click="item.ApprovalStatus== null ? deleteFeeApplyApproval(item.Id) : null">mdi-delete</v-icon>
                </div>
            </template>
        </v-data-table>
    </v-card>

    <FeeApplyDetailDialog v-model="feeApplyDetailDialog.visible" :detail="feeApplyDetailDialog.detail" :title="feeApplyDetailDialog.title" />
    <FeeApplyEditDialog v-model="feeApplyEditDialog.visible" @result="feeApplyEditDialogResult" :edit="feeApplyEditDialog.edit" :title="feeApplyEditDialog.title" />
    <ApprovalDialog v-model="approvalDialog.visible" @result="approvalDialogResult" :title="approvalDialog.title" :content="approvalDialog.content" :kind="approvalDialog.kind" :func="approvalDialog.func" :param="approvalDialog.id" />
    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
</template>


<script setup lang="ts">
    import { get, type ApiResponse } from '@/services/api';
    import { ref, watch, computed, defineProps } from 'vue';
    import { type FeeApplyApproval } from '@/types/apiInterface';
    import { type FeeApplyEditDialogConfig, type ApprovalDialogConfig, type FeeApplyDetailDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { useStore } from 'vuex';
    import MessageDialog from '@/components/MessageDialog.vue';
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
        'update:modelValue': [val: boolean],
        'result': [val: boolean],
        'select': [val: number],
        'delete': [val: number]
    }>();

    const isDisabled = ref(false);
    const actionMode = ref('');
    const selected = ref([]);
    const feeApplyApprovalData = ref<FeeApplyApproval[] | null>([]);
    const headers = ref([
        { title: '申請人', key: 'FeeApply[0].UserInfo.EnglishName', align: 'start' },
        { title: '費用類型', key: 'FeeType' },
        { title: '請款類別', key: 'FeeApply[0].PaymentType.TypeName' },
        { title: '請款金額', key: 'Total' },
        { title: '指定撥款日(專案)', key: 'PaymentDate' },
        { title: '請款日期', key: 'CreateDate' },
        { title: '申請事由', key: 'FeeApplyName' },
        { title: '備註', key: 'Memo', sortable: false },
        { title: '簽核狀態', key: 'ApprovalStatus', sortable: false },
        { title: '撥款狀態', key: 'PaymentStatus', sortable: false },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
    const feeApplyEditDialog = ref<FeeApplyEditDialogConfig>({
        visible: false,
        edit: null,
        title: '',
        feeApplyName: ''
    });
    const feeApplyDetailDialog = ref<FeeApplyDetailDialogConfig>({
        visible: false,
        detail: null,
        title: '',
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
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });

    watch(() => props.data, (newVal) => {
        //if (newVal) {
        //    feeApplyApprovalData.value = newVal;
        //}
        if (newVal) {
            feeApplyApprovalData.value = newVal.map(item => ({
                ...item,
                selectable: item.ApprovalStatus == null ? true: false,
                Memo: item.ProjectManagement?.ProjectName ?? ''
            }));
        }
    });

    watch(() => selected.value, async (newVal: any) => {
        emit('select', newVal);
    });

    watch(() => feeApplyEditDialog.value.visible, (newVal) => {
        if (!newVal) {
            searchApprovalItem();
        }
    });
        
    const role = computed(() => {
        return Number(store.state.Role);
    });

    const getRoleTemplate = () => {
        if (Number(store.state.Role) === 3) {
            return true;
        }
        else {
            return false;
        }
    }

    const searchApprovalItem = async () => {
        const url = '/api/Main/FeeApplyApproval';

        try {
            const response: ApiResponse<FeeApplyApproval[]> = await get<FeeApplyApproval[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                feeApplyApprovalData.value = data?.length
                    ? data.map(item => ({
                        ...item,
                        selectable: item.ApprovalStatus == null ? true : false
                    }))
                    : [];

            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const bindApproval = (item: any, func: string, field?: string) => {
        let Status;
        Status = item.ApprovalStatus;

        let isFinish;
        if (Status == true) {
            isFinish = true;
        }
        else if (Status == false) {
            isFinish = false;
        }
        else {
            if (Number(store.state.Role) === 3) {
                isFinish = false;
            }
        }

        switch (func) {
            case 'style':
                return isFinish;
                break;

            case 'text':
                if (Status == true) {
                    return '已審核';
                }
                else if (Status == false) {
                    return '不同意';
                }
                else {
                    if (Number(store.state.Role) === 3) {
                        return '未審核';
                    }
                    else {
                        return '審核';
                    }
                }
                break;

            default:
        }
    };

    const bindApproval2 = (item: any, func: string, field?: string) => {
        let Status;
        Status = item.PaymentStatus;

        let isFinish;
        if (Status == true) {
            isFinish = true;
        }
        else if (Status == false) {
            isFinish = false;
        }
        else {
            if (Number(store.state.Role) === 3) {
                isFinish = false;
            }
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
                    if (Number(store.state.Role) === 3) {
                        return '未撥款';
                    }   
                    else {
                        return '撥款';
                    }
                }
                break;

            default:
        }
    };

    const editApproval = (item: FeeApplyApproval, kind: string) => {
        approvalDialog.value.title = '申請事由：' + item.FeeApplyName;
        approvalDialog.value.func = 'FeeApply';
        approvalDialog.value.id = item.Id;
        approvalDialog.value.content = item.ApprovalContent ?? '';
        approvalDialog.value.kind = kind;
        approvalDialog.value.visible = true;
    };

    const editFeeApply = (item: FeeApplyApproval) => {
        actionMode.value = '更新';
        feeApplyEditDialog.value.title = "編輯費用紀錄";
        feeApplyEditDialog.value.edit = item.FeeApply;
        feeApplyEditDialog.value.feeApplyName = item.FeeApplyName;
        feeApplyEditDialog.value.visible = true;
    };

    const detailFeeApply = (item: FeeApplyApproval) => {
        actionMode.value = '檢視';        
        feeApplyDetailDialog.value.title = "檢視費用紀錄";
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

    const feeApplyEditDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchApprovalItem();
            confirmResult(true);
        } else {
            confirmResult(false);
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
    };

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
