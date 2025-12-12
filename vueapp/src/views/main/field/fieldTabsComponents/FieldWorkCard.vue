<template>
    <v-card class="custom-outlined-card mt-5" variant="outlined">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="props.data"
                      item-value="Id"
                      :sort-by="[{ key: 'FieldWorkDateS', order: 'desc' }]"
                      return-object
                      show-select>
            <template v-slot:item.FieldWorkDateS="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
            </template>
            <template v-slot:item.FieldWorkDateE="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
            </template>
            <template v-slot:item.FieldTime="{ item }">
                <td>{{ item.TotalHours }}</td>
            </template>
            <template v-slot:item.EditDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
            </template>
            <template v-slot:item.Action="{ item }">
                <v-icon v-permission="[20]" color="primary" @click="editFieldWork(item)">mdi-lead-pencil</v-icon>
                <v-icon v-permission="[21]" color="primary" @click="deleteFieldWork(item.Id)">mdi-delete</v-icon>
            </template>
        </v-data-table>
    </v-card>


    <FieldWorkEditDialog v-model="fieldEditDialog.visible" @result="fieldDialogResult" :add="fieldEditDialog.add" :edit="fieldEditDialog.edit" />
</template>


<script setup lang="ts">
    import { ref, watch, defineProps, computed } from 'vue';
    import { useStore } from 'vuex';
    import { type FieldWork } from '@/types/apiInterface';
    import { type FieldWorkEditDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { get, type ApiResponse } from '@/services/api';
    import FieldWorkEditDialog from '@/components/main/field/FieldWorkEditDialog.vue';

    const store = useStore();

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
        { title: '人員', key: 'UserInfo.EnglishName', sortable: false },
        { title: '外勤日期(起)', key: 'FieldWorkDateS' },
        { title: '外勤日期(迄)', key: 'FieldWorkDateE' },
        { title: '合計時間(單位: 時)', key: 'FieldTime' },
        { title: '地點', key: 'FieldLocation.Location' },
        { title: '勤務說明', key: 'Memo', sortable: false },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
    const fieldEditDialog = ref<FieldWorkEditDialogConfig>({
        visible: false,
        add: null,
        edit: null,
    });


    watch(() => selected.value, (newVal: any) => {        
        emit('select', newVal);
    });

    watch(() => props.data, (newData) => {
        if (newData) {
            newData.forEach(async (item) => {
                item.TotalHours = await calculateFieldWorkTime(item.FieldWorkDateE, item.FieldWorkDateS);
            });
        }
    }, { immediate: true });

    const calculateFieldWorkTime = async (dateE: any, dateS: any) => {
        if (!dateE || !dateS) return '';
        let hours = 0;
        const url = '/api/Main/TakeLeave/GetTakeLeaveTotalHours';
        const data: TakeLeaveViewModel = {
            TakeLeaveDateS: formatDateToString(dateS, { pattern: 'YYYY-MM-DD' }),
            TakeLeaveDateE: formatDateToString(dateE, { pattern: 'YYYY-MM-DD' }),
            TSimeS: new Date(dateS).getHours().toString().padStart(2, '0'),
            TSimeE: new Date(dateS).getMinutes().toString().padStart(2, '0'),
            TEimeS: new Date(dateE).getHours().toString().padStart(2, '0'),
            TEimeE: new Date(dateE).getMinutes().toString().padStart(2, '0'),
            WorkS: store.state.UserData.Company.WorkHourStart,
            WorkE: store.state.UserData.Company.WorkHourEnd,
            LunchS: store.state.UserData.Company.LunchBreakStart,
            LunchE: store.state.UserData.Company.LunchBreakEnd,
        }

        try {
            const response: ApiResponse<any> = await get<any>(url, data);
            if (response.StatusCode === 200) {
                hours = response.Data;
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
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

    const fieldDialogResult = (isSuccess: boolean) => {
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