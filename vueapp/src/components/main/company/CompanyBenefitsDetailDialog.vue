<template>
    <v-dialog v-model="dialogVisible" max-width="1200px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <v-container>
                    <v-data-table :headers="headers"
                                  :items="companyBenefitsData">
                        <template v-slot:top>
                            <v-toolbar flat>
                                <v-toolbar-title> {{ formatDateToString(IEDDate,{ pattern: 'YYYY-MM' }) }}月份 收支明細表</v-toolbar-title>
                            </v-toolbar>
                        </template>
                        <template v-slot:item.IEDate="{ value }">
                            <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
                        </template>
                        <template v-slot:item.Type="{ value }">
                            <td>
                                <v-chip :style="{ backgroundColor: value === 'Income' ? '#153d77' : '#F06445' }" color="white" label>
                                    {{ displayNameForBenefitsType(value) }}
                                </v-chip>
                            </td>
                        </template>
                    </v-data-table>
                </v-container>
            </v-card-text>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref,watch } from 'vue';
    import { type CompanyBenefits, type CompanyBenefitsStatisticsViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForBenefitsType } from '@/utils/conversionUtils';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        detail: {
            type: Object as () => CompanyBenefitsStatisticsViewModel | null,
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean]
    }>();


    const formTitle = ref('');
    const dialogVisible = ref(false);
    const IEDDate = ref('');
    const companyBenefitsData = ref<CompanyBenefits[] | null>([]);
    const headers = ref([
        { title: '', key: 'Type' },
        { title: '收支日期', key: 'IEDate' },
        { title: '單據(發票)號碼', key: 'ReceiptNumber', sortable: false },
        { title: '類別', key: 'ProductType', sortable: false },
        { title: '品名', key: 'ProductName', sortable: false },
        { title: '金額', key: 'Price' },
        { title: '備註', key: 'Memo', sortable: false }
    ]);


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.detail, (newVal) => {
        if (newVal) {
            formTitle.value = '檢視帳目';
            IEDDate.value = newVal.MonthYear;
            companyBenefitsData.value = newVal.CompanyBenefits;
        }
    });

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
