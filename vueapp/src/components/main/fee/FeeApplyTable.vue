<template>
    <v-card class="custom-outlined-card mt-5">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="props.data"
                      item-value="Id"
                      :sort-by="[{ key: 'CreateDate', order: 'desc' }]"
                      return-object
                      :show-select="props.cbx">
            <template v-slot:item.InvoiceDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.Subtotal="{ item }">
                <td>{{ item.Count * item.Price }}</td>
        </template>
            <template v-slot:item.Memo="{ item }">
                <td>{{ item.Memo }}</td>
            </template>
            <template v-slot:item.Action="{ item }">
                <div v-if="props.func">
                    <v-icon color="primary" @click="editFeeApply(item)">mdi-lead-pencil</v-icon>
                    <v-icon color="primary" @click="deleteFeeApply(item)">mdi-delete</v-icon>
                </div>
            </template>
        </v-data-table>
    </v-card>


    <FeeApplyFormDialog v-model="feeApplyFormDialog.visible" @result="feeApplyFormDialogResult" @edit="editFeeApplyForm" :edit="feeApplyFormDialog.edit" />
</template>


<script setup lang="ts">
    import { ref, watch, computed } from 'vue';
    import { type FeeApply } from '@/types/apiInterface';
    import { type FeeApplyFormDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { useStore } from 'vuex';

    import FeeApplyFormDialog from '@/components/main/fee/FeeApplyFormDialog.vue';

    const store = useStore();

    const props = defineProps({
        data: {
            type: Object as () => FeeApply[] | null,
            required: true,
        },
        func: {
            type: String,
            default:''
        },
        cbx: {
            type: String,
            default:''
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: boolean],
        'result': [val: boolean],
        'edit': [val: FeeApply],
        'delete': [val: FeeApply],
        'checkApproval': [val: FeeApply[]]
    }>();

    const selected = ref<FeeApply[]>([]);
    const actionMode = ref('');
    const headers = ref([
        { title: '項目', key: 'ProductName', align: 'start', sortable: false },
        { title: '費用類型', key: 'Type', sortable: false },
        { title: '請款類別', key: 'PaymentType.TypeName', sortable: false },
        { title: '發票號碼', key: 'InvoiceNumber', sortable: false },
        { title: '發票日期', key: 'InvoiceDate' },
        { title: '單位', key: 'Unit' },
        { title: '數量(公里)', key: 'Count' },
        { title: '單價', key: 'Price' },
        { title: '小計', key: 'Subtotal', sortable: false },
        { title: '備註', key: 'Memo', sortable: false },
        { title: '動作', key: 'Action', sortable: false }
    ]);
    const feeApplyFormDialog = ref<FeeApplyFormDialogConfig>({
        visible: false,
        add:null,
        edit: null
    });

    const role = computed(() => {
        return Number(store.state.Role);
    });


    watch(() => selected.value, (newVal) => {
        if (newVal) {           
            emit('checkApproval', newVal);
        }
    });

    const editFeeApply = (fee: FeeApply) => {
        actionMode.value = '更新';
        feeApplyFormDialog.value.edit = fee;
        feeApplyFormDialog.value.visible = true;

        emit('edit', fee);
    };

    //明細資料有更新要重新勾選
    const editFeeApplyForm = (fee: FeeApply) => {
        if (selected.value.some(item => item.Id === fee.Id)) {
            selected.value = selected.value.filter(item => item.Id !== fee.Id);
        }
    };

    const deleteFeeApply = (fee: FeeApply) => {
        emit('delete', fee);
    };

    const feeApplyFormDialogResult = (isSuccess: boolean) => {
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



