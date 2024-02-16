<template>
    <v-card class="custom-outlined-card mt-5" variant="outlined">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="fieldViewModelData"
                      item-value="Id"
                      :sort-by="[{ key: 'OnBoardDate', order: 'asc' }]"
                      return-object
                      show-select>
            <template v-slot:item.OnBoardDate="{ value }">
                <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
            </template>
        </v-data-table>
    </v-card>
</template>


<script setup lang="ts">
    import { ref, watch, defineProps } from 'vue';
    import { type FieldWork, type FieldWorkStatisticsViewModel } from '@/types/apiInterface';
    import { type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    const props = defineProps({
        data: {
            type: Object as () => FieldWorkStatisticsViewModel[] | null,
            required: true,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
        'select': [val: Number]
    }>();

    const fieldViewModelData = ref<FieldWorkStatisticsViewModel[] | null>([]);
    const selected = ref([]);
    const headers = ref([
        { title: '人員', key: 'EnglishName', align: 'start', sortable: false },
        { title: '到職期間', key: 'OnBoardDate' },
        { title: '累積外勤時間(單位: 時)', key: 'FieldTime' },
        { title: '累積外勤次數', key: 'FieldTimes' }
    ]);


    watch(() => props.data, (newVal) => {
        if (newVal) {
            fieldViewModelData.value = newVal;
        }
    });

    watch(() => selected.value, (newVal: any) => {
        emit('select', newVal);
    });
</script>