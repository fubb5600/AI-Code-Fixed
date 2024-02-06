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

            <v-card-item class="pa-10">
               <FeeApplyTable :param="feeApplyData" @result="feeApplyTableResult" @delete="deleteResult" />
            </v-card-item>

            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>


    <FeeApplyFormDialog v-model="feeApplyFormDialog.visible" @result="feeApplyFormDialogResult" :edit="feeApplyFormDialog.edit" />
    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
</template>



<script setup lang="ts">
    import { ref, defineProps, watch } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type FeeApply, type DeleteViewModel } from '@/types/apiInterface';
    import { type FeeApplyFormDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import FeeApplyTable from '@/components/main/fee/FeeApplyTable.vue';
    import FeeApplyFormDialog from '@/components/main/fee/FeeApplyFormDialog.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        edit: {
            type: Array as any,
            required: true,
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

    const formTitle = ref('');
    const actionMode = ref('');
    const dialogVisible = ref(false);
    const feeApplyData = ref<FeeApply[] | null>([]);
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
        formTitle.value = '編輯費用清單';
        feeApplyData.value = newVal;
    });

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });


    // For FeeApplyTable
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