<template>
    <v-card class="custom-outlined-card mt-5" variant="outlined">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="props.data"
                      item-value="Id"
                      :sort-by="[{ key: 'OnBoardDate', order: 'asc' }]">
            <template v-slot:item.OnBoardDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.Action2="{ item }">
                <td><v-btn v-permission="[67]" :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item,'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="editSalary(item)"></v-btn></td>
            </template>
            <template v-slot:item.Action="{ item }">
                <v-icon v-permission="[15]" color="primary" @click="editAnnual(item.UserInfoId)">mdi-lead-pencil</v-icon>
                <v-icon v-permission="[16]" color="primary" @click="deleteAnnual(item.UserInfoId)">mdi-delete</v-icon>
            </template>
        </v-data-table>
    </v-card>

    <SalaryEditDialog v-model="salaryEditDialog.visible" @result="salaryDialogResult" :add="salaryEditDialog.add" />
    <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
</template>


<script setup lang="ts">
    import { ref, defineProps } from 'vue';
    import { del, type ApiResponse } from '@/services/api';
    import { type DeleteDialogConfig, type SalaryEditDialogConfig } from '@/types/vueInterface';
    import { type AnnualLeaveViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import DeleteDialog from '@/components/DeleteDialog.vue';
    import SalaryEditDialog from '@/components/main/attendance/SalaryEditDialog.vue';

    const props = defineProps({
        data: {
            type: Object as () => AnnualLeaveViewModel[] | null,
            required: true,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
        'switchToTab': [val: Number]
    }>();


    const switchToTab = ref(2);
    const headers = ref([
        { title: '人員', key: 'EnglishName', align: 'start', sortable: false },
        { title: '年資', key: 'Seniority' },
        { title: '特休假轉換薪資', key: 'Action2' },
        { title: '特休剩餘時數', key: 'UnUseHours' },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
    const salaryEditDialog = ref<SalaryEditDialogConfig>({
        visible: false,
        add: null
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });


    const editSalary = (annual: AnnualLeaveViewModel) => {
        salaryEditDialog.value.add = annual;
        salaryEditDialog.value.visible = true;
    };

    const deleteAnnual = (Id: number) => {
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteData = async (Id: number) => {
        const url = '/api/Main/AnnualLeave';
        const data = { UserInfoId: Id };

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.log(error.message);
            confirmResult(false);
        }
    };

    const deleteDialogResult = async (Id: number) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const salaryDialogResult = (isSuccess: boolean) => {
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
                    return '已轉';
                }
                else if (Status == false) {
                    return '未轉';
                }
                else {
                    return '薪資轉換';
                }
                break;

            default:
        }
    };

    const editAnnual = (Id: number) => {
        emit('switchToTab', Id);
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
    };
</script>