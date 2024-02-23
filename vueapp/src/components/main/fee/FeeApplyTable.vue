<template>
    <v-table class="styled-table">
        <thead>
            <tr>
                <th class="font-weight-medium text-subtitle-1">品名</th>
                <th class="font-weight-medium text-subtitle-1">請款類別</th>
                <th class="font-weight-medium text-subtitle-1">發票號碼</th>
                <th class="font-weight-medium text-subtitle-1">發票日期</th>
                <th class="font-weight-medium text-subtitle-1">單位</th>
                <th class="font-weight-medium text-subtitle-1">數量</th>
                <th class="font-weight-medium text-subtitle-1">單價</th>
                <th class="font-weight-medium text-subtitle-1">小計</th>
                <th class="font-weight-medium text-subtitle-1">備註</th>
                <th class="font-weight-medium text-subtitle-1 text-center">動作</th>
            </tr>
        </thead>
        <tbody>
            <tr v-for="(item,index) in props.data" :key="item.Id">
                <td>{{ item.ProductName }}</td>
                <td>{{ item.PaymentType.TypeName }}</td>
                <td>{{ item.InvoiceNumber }}</td>
                <td>{{ formatDateToString(item.InvoiceDate,{ pattern: 'YYYY-MM-DD' }) }}</td>
                <td>{{ item.Unit }}</td>
                <td>{{ item.Count }}</td>
                <td>{{ item.Price }}</td>
                <td>{{ item.Count * item.Price }}</td>
                <td>{{ item.Memo }}</td>
                <td class="text-center">
                    <v-icon color="primary" @click="editFeeApply(item)">mdi-lead-pencil</v-icon>
                    <v-icon color="primary" @click="deleteFeeApply(item.Id)">mdi-delete</v-icon>
                </td>
            </tr>
        </tbody>
    </v-table>


    <FeeApplyFormDialog v-model="feeApplyFormDialog.visible" @result="feeApplyFormDialogResult" :edit="feeApplyFormDialog.edit" />
</template>


<script setup lang="ts">
    import { ref, defineProps, defineEmits, watch } from 'vue';
    import { type FeeApply } from '@/types/apiInterface';
    import { type FeeApplyFormDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import FeeApplyFormDialog from '@/components/main/fee/FeeApplyFormDialog.vue';

    const props = defineProps({
        data: {
            type: Object as () => FeeApply[] | null,
            required: true,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
        'delete': [val: Number]
    }>();

  
    const actionMode = ref('');
    const feeApplyData = ref<FeeApply[] | null>([]);
    const feeApplyFormDialog = ref<FeeApplyFormDialogConfig>({
        visible: false,
        add:null,
        edit: null,
        id:0
    });


    watch(() => props.data, (newVal) => {
        feeApplyData.value = newVal;
    });

    const editFeeApply = (fee: FeeApply) => {
        actionMode.value = '更新';
        feeApplyFormDialog.value.edit = fee;
        feeApplyFormDialog.value.visible = true;
    };

    const deleteFeeApply = (Id: number) => {
        emit('delete', Id);
    };

    const feeApplyFormDialogResult = async (isSuccess: boolean) => {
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



<style scoped>
    .v-table {
        padding-top: 0px !important;
    }

    .styled-table thead th:first-child {
        border-radius: 10px 0px 0px 0px;
    }

    .styled-table thead th:last-child {
        border-radius: 0px 10px 0px 0px;
    }

    .styled-table th {
        background-color: #2469ce;
        color: #ffffff !important;
        height: 75px;
    }

    .styled-table td {
        background-color: #ffffff;
    }

    .styled-table tr {
        border-bottom: 1px solid #dddddd;
    }

        .styled-table tr:last-of-type td {
            border-bottom: 2px solid #2469ce !important;
        }

        .styled-table tr:nth-of-type(even) td {
            background-color: #f3f3f3;
        }
</style>