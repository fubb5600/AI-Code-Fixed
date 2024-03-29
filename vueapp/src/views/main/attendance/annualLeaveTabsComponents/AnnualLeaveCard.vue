<template>
    <v-card class="custom-outlined-card mt-5" variant="outlined">
        <v-data-table :headers="headers"
                      :items="props.data"
                      item-value="Id"
                      :sort-by="[{ key: 'CreateDate', order: 'desc' }]">
            <template v-slot:item.CreateDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
            </template>
            <template v-slot:item.TakeLeaveDateS="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
            </template>
            <template v-slot:item.TakeLeaveDateE="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
            </template>
            <template v-slot:item.ApprovalStatus="{ item }">
                <td><v-btn v-permission="[14]" :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item,'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="editApproval(item, 'takeApprovalStatus')"></v-btn></td>
            </template>
        </v-data-table>
    </v-card>
</template>


<script setup lang="ts">
    import { ref, defineProps } from 'vue';
    import { type TakeLeave } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';


    const props = defineProps({
        data: {
            type: Object as () => TakeLeave[] | null,
            required: true
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean]
    }>();

    const headers = ref([
        { title: '登錄日期', key: 'CreateDate' },
        { title: '登錄日期', key: 'UserInfo.EnglishName' },
        { title: '特休日期(起)', key: 'TakeLeaveDateS' },
        { title: '特休日期(迄)', key: 'TakeLeaveDateE' },
        { title: '合計時間(單位: 時)', key: 'TotalHours' },
        { title: '備註', key: 'Memo', sortable: false },
        { title: '簽核狀態', key: 'ApprovalStatus' }
    ]);
   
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
                    return '已簽核';
                }
                else if (Status == false) {
                    return '未簽核';
                }
                else {
                    return '審核';
                }
                break;

            default:
        }
    };
</script>