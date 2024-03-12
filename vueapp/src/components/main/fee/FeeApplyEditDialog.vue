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

            <v-card-item class="pa-10">
                <v-btn color="secondary" variant="flat" prepend-icon="mdi-plus" @click="addFeeApply" v-if="!checkPermission(role)">
                    新增費用
                </v-btn>

                <div class="mt-8">
                    <FeeApplyTable :data="feeApplyData" :func="false" @result="feeApplyTableResult" @delete="deleteResult" />
                </div>
            </v-card-item>

            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>


    <FeeApplyFormDialog v-model="feeApplyFormDialog.visible" @result="feeApplyFormDialogResult" :add="feeApplyFormDialog.add" :edit="feeApplyFormDialog.edit" />
    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
</template>



<script setup lang="ts">
    import { ref, defineProps, watch, computed } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type FeeApply, type FeeApplyViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { type FeeApplyFormDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { checkPermission } from '@/utils/conversionUtils';
    import { useStore } from 'vuex';

    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import FeeApplyTable from '@/components/main/fee/FeeApplyTable.vue';
    import FeeApplyFormDialog from '@/components/main/fee/FeeApplyFormDialog.vue';

    const store = useStore();

    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        edit: {
            type: Array as any,
            required: true,
        },
        title: {
            type: String,
            default: ''
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    const formTitle = ref('');
    const actionMode = ref('');
    const dialogVisible = ref(false);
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


    watch(() => props.edit, (newVal) => {
        feeApplyData.value = newVal;
    });

    watch(() => props.title, (newVal) => {
        formTitle.value = `編輯 [${newVal}] 費用清單`;
    });

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    
    const role = computed(() => {
        return Number(store.state.Role);
    });

    const searchItem = async () => {

        const feeApplyApprovalId = feeApplyData.value!.map(item => item.FeeApplyApprovalId)[0];

        const url = '/api/Main/FeeApply/GetApproval';
        const param = {
            Id: feeApplyApprovalId
        }

        try {
            const response: ApiResponse<FeeApply[]> = await get<FeeApply[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                feeApplyData.value = data || [];
            } else {
                feeApplyData.value = [];
            }
        } catch (error: any) {
            openErrorDialog('查詢失敗！');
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
                await searchItem();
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

    const editFeeApply = (fee: FeeApply) => {
        actionMode.value = '更新';
        feeApplyFormDialog.value.edit = fee;
        feeApplyFormDialog.value.visible = true;
    };

    const addFeeApply = () => {
        actionMode.value = '新增';
        feeApplyFormDialog.value.add = Object.assign({}, defaultData.value);
        const feeApplyApprovalId = feeApplyData.value!.map(item => item.FeeApplyApprovalId)[0];
        const paymentTypeId = feeApplyData.value!.map(item => item.PaymentTypeId)[0];
        feeApplyFormDialog.value.add = { ...feeApplyFormDialog.value.add, FeeApplyApprovalId: feeApplyApprovalId, PaymentTypeId: paymentTypeId };
        feeApplyFormDialog.value.visible = true;
    };

    const deleteFeeApply = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const feeApplyTableResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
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

    const deleteResult = async (Id: number) => {
        if (Id) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = [Id];
            deleteDialog.value.visible = true;
        }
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