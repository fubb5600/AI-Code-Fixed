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
            <template v-slot:item.Action="{ item }">
                <v-icon v-permission="[20]" color="primary" @click="editFieldWork(item.UserInfoId)">mdi-lead-pencil</v-icon>
                <!--<v-icon color="primary" @click="deleteFieldWork(item.Id)">mdi-delete</v-icon>-->
            </template>
        </v-data-table>
    </v-card>
</template>


<script setup lang="ts">
    import { ref, defineProps } from 'vue';
    import { type FieldWorkStatisticsViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import FieldWorkEditDialog from '@/components/main/field/FieldWorkEditDialog.vue';

    const props = defineProps({
        data: {
            type: Object as () => FieldWorkStatisticsViewModel[] | null,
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
        { title: '到職期間', key: 'OnBoardDate' },
        { title: '累積外勤時間(單位: 時)', key: 'FieldTime' },
        { title: '累積外勤次數', key: 'FieldTimes' },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);

    const editFieldWork = (Id: number) => {
        emit('switchToTab', Id);
    };
</script>