<template>
    <v-card class="custom-outlined-card mt-5" variant="outlined">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="props.data"
                      item-value="Id"
                      :sort-by="[{ key: 'FieldWorkDate', order: 'desc' }]"
                      return-object
                      show-select>
            <template v-slot:item.FieldWorkDateS="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
            </template>
            <template v-slot:item.FieldWorkDateE="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
            </template>
            <template v-slot:item.FieldTime="{ item }">
                <td>{{ calculateTimeDifference(item.FieldWorkDateE, item.FieldWorkDateS) }}</td>
            </template>
            <template v-slot:item.EditDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
            </template>
            <template v-slot:item.Action="{ item }">
                <v-icon color="primary" @click="editFieldWork(item)">
                    mdi-lead-pencil
                </v-icon>
                <v-icon color="primary" @click="deleteFieldWork(item.Id)">mdi-delete</v-icon>
            </template>
        </v-data-table>
    </v-card>


    <FieldWorkEditDialog v-model="fieldEditDialog.visible" @result="fieldDialogResult" :add="fieldEditDialog.add" :edit="fieldEditDialog.edit" />
</template>


<script setup lang="ts">
    import { ref, watch, defineProps } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type FieldWork, type FeeApplyApprovalQueryViewModel } from '@/types/apiInterface';
    import { type ApprovalDialogConfig, type FeeApplyTableConfig, type MessageDialogConfig, type DeleteDialogConfig, type FieldWorkEditDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import FieldWorkEditDialog from '@/components/main/field/FieldWorkEditDialog.vue';


    const props = defineProps({
        data: {
            type: Object as () => FieldWork[] | null,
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
    const headers = ref([
        { title: '登錄日期', key: 'EditDate' },
        { title: '人員', key: 'UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '外勤日期(起)', key: 'FieldWorkDateS' },
        { title: '外勤日期(迄)', key: 'FieldWorkDateE' },
        { title: '合計時間(單位: 時)', key: 'FieldTime' },
        { title: '地點', key: 'FieldLocation.UnitName' },
        { title: '勤務說明', key: 'Memo', sortable: false },
        { title: '動作', key: 'Action', sortable: false }
    ]);
    const fieldEditDialog = ref<FieldWorkEditDialogConfig>({
        visible: false,
        add: null,
        edit: null,
    });


    watch(() => selected.value, (newVal: any) => {
        emit('select', newVal);
    });

    const calculateTimeDifference = (dateE: any, dateS: any) => {
        if (!dateE || !dateS) return ''; 
        const hours = new Date(dateE).getHours() - new Date(dateS).getHours(); 
        return hours;
    };

    const editFieldWork = (fieldWork: FieldWork) => {
        actionMode.value = '更新';
        fieldEditDialog.value.edit = fieldWork;
        fieldEditDialog.value.visible = true;
    };

    const deleteFieldWork = (Id: number) => {
        emit('delete', Id);
    };

    const fieldDialogResult = async (isSuccess: boolean) => {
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