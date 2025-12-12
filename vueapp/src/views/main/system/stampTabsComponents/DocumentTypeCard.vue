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
                <v-icon v-permission="[43]" color="primary" @click="editDocumentType(item)">mdi-lead-pencil</v-icon>
                <v-icon v-permission="[45]" color="primary" @click="deleteDocumentType(item.Id)">mdi-delete</v-icon>
            </template>
        </v-data-table>
    </v-card>


    <DocumentTypeEditDialog v-model="documentTypeEditDialog.visible" @result="documentTypeDialogResult" :add="documentTypeEditDialog.add" :edit="documentTypeEditDialog.edit" />
</template>


<script setup lang="ts">
    import { ref, watch } from 'vue';
    import { type DocumentType  } from '@/types/apiInterface';
    import { type DocumentTypeEditDialogConfig } from '@/types/vueInterface';

    import DocumentTypeEditDialog from '@/components/main/system/DocumentTypeEditDialog.vue';


    const props = defineProps({
        data: {
            type: Object as () => DocumentType[] | null,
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
        { title: '文書類別', key: 'TypeName' },
        { title: '說明', key: 'Memo', sortable: false },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
    const documentTypeEditDialog = ref<DocumentTypeEditDialogConfig>({
        visible: false,
        add: null,
        edit: null,
    });


    watch(() => selected.value, (newVal: any) => {
        emit('select', newVal);
    });

    const editDocumentType = (doc: DocumentType) => {
        actionMode.value = '更新';
        documentTypeEditDialog.value.edit = doc;
        documentTypeEditDialog.value.visible = true;
    };

    const deleteDocumentType = (Id: number) => {
        emit('delete', Id);
    };

    const documentTypeDialogResult = (isSuccess: boolean) => {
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