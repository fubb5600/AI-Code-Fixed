<template>
    <v-card class="custom-outlined-card mt-5" variant="outlined">
        <v-data-table v-model="selected"
                      :headers="headers"
                      :items="props.data"
                      item-value="Id"
                      return-object
                      show-select>
            <template v-slot:item.File="{ item }">
                <td>{{ }}</td>
            </template>
            <template v-slot:item.Action="{ item }">
                <v-icon v-permission="[42]" color="primary" @click="editStampType(item)">mdi-lead-pencil</v-icon>
                <v-icon v-permission="[44]" color="primary" @click="deleteStampType(item.Id)">mdi-delete</v-icon>
            </template>
        </v-data-table>
    </v-card>


    <StampTypeEditDialog v-model="stampTypeEditDialog.visible" @result="stampTypeDialogResult" :add="stampTypeEditDialog.add" :edit="stampTypeEditDialog.edit" />
</template>


<script setup lang="ts">
    import { ref, watch } from 'vue';
    import { type StampType } from '@/types/apiInterface';
    import { type StampTypeEditDialogConfig } from '@/types/vueInterface';

    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import StampTypeEditDialog from '@/components/main/system/StampTypeEditDialog.vue';


    const props = defineProps({
        data: {
            type: Object as () => StampType[] | null,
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
        { title: '設定人', key: 'UserInfo.EnglishName', sortable: false },
        { title: '印章名稱', key: 'TypeName' },
        { title: '說明', key: 'Memo', sortable: false },
        { title: '圖片', key: 'FileName', sortable: false },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
    const stampTypeEditDialog = ref<StampTypeEditDialogConfig>({
        visible: false,
        add: null,
        edit: null,
    });


    watch(() => selected.value, (newVal: any) => {
        emit('select', newVal);
    });

    const editStampType = (stamp: StampType) => {
        actionMode.value = '更新';
        stampTypeEditDialog.value.edit = stamp;
        stampTypeEditDialog.value.visible = true;
    };

    const deleteStampType = (Id: number) => {
        emit('delete', Id);
    };

    const stampTypeDialogResult = (isSuccess: boolean) => {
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