<template>
    <v-card class="custom-outlined-card mt-5" variant="outlined">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="props.data"
                      item-value="Id"
                      :sort-by="[{ key: 'UserInfoId', order: 'desc' }]">
            <template v-slot:item.SettlementDateS="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.SettlementDateE="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
            <template v-slot:item.Settlements="{ item }">
                <td>{{ caculateSettlement(item.Settlements) }}</td>
            </template>
        </v-data-table>
    </v-card>
</template>


<script setup lang="ts">
    import { ref } from 'vue';
    import { type SettlementViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';


    const props = defineProps({
        data: {
            type: Object as () => SettlementViewModel[] | null,
            required: true
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
    }>();

    const headers = ref([
        { title: '人員', key: 'EnglishName' },
        { title: '結算日期(起)', key: 'SettlementDateS' },
        { title: '結算日期(迄)', key: 'SettlementDateE' },
        { title: '特休天數', key: 'AnnualLeaveDays' },
        { title: '特休剩餘時數', key: 'UnUseHours' },
        { title: '結算', key: 'Settlements' }
    ]);

    const caculateSettlement = (item: SettlementViewModel[]) => {
        if (item && item.length > 0) {
            const totalSettlement = item.reduce((total, currentValue) => total + currentValue.SettlementAmount, 0);
            return totalSettlement;
        }

        return 0;
    };
</script>