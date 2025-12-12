<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <div class="d-flex align-center gap-2 mt-5">
                <v-btn v-permission="[46,47]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                    匯出
                </v-btn>
                <v-btn v-permission="[40]" prepend-icon="mdi-plus" color="secondary" @click="addStampType">
                    新增用印類別
                </v-btn>
                <v-btn v-permission="[41]" prepend-icon="mdi-plus" color="secondary" @click="addDocumentType">
                    新增文書類別
                </v-btn>

                <v-spacer></v-spacer>
                <div v-if="selected.length > 0">
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[44,45]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMulti(selected)">
                        刪除
                    </v-btn>
                </div>
            </div>

            <div>
                <v-tabs v-model="tab" color="secondary" align-tabs="start" stacked class="mt-8">
                    <v-tab :value="1">印章類別</v-tab>
                    <v-tab :value="2">文書類別</v-tab>
                </v-tabs>
                <v-window v-model="tab">
                    <v-window-item :value="1">
                        <StampTypeCard :data="stampData" @select="selectedStampTypeResult" @delete="deleteStampTypeResult" @result="stampTypeDialogResult" />
                    </v-window-item>
                    <v-window-item :value="2">
                        <DocumentTypeCard :data="documentData" @select="selectedDocumentpTypeResult" @delete="deleteDocumentTypeResult" @result="documentTypeDialogResult" />
                    </v-window-item>
                </v-window>
            </div>
        </v-card-item>


        <StampTypeEditDialog v-model="stampTypeEditDialog.visible" @result="stampTypeDialogResult" :add="stampTypeEditDialog.add" :edit="stampTypeEditDialog.edit" />
        <DocumentTypeEditDialog v-model="documentTypeEditDialog.visible" @result="documentTypeDialogResult" :add="documentTypeEditDialog.add" :edit="documentTypeEditDialog.edit" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type StampType, type DocumentType, type StampTypeViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { type StampTypeEditDialogConfig, type DocumentTypeEditDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForTableType } from '@/utils/conversionUtils';


    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import StampTypeCard from '@/views/main/system/stampTabsComponents/StampTypeCard.vue';
    import DocumentTypeCard from '@/views/main/system/stampTabsComponents/DocumentTypeCard.vue';
    import StampTypeEditDialog from '@/components/main/system/StampTypeEditDialog.vue';
    import DocumentTypeEditDialog from '@/components/main/system/DocumentTypeEditDialog.vue';


    const tab = ref(null);
    const actionMode = ref('');
    const isStamp = ref(false);
    const isSuccess = ref(false);
    const selected = ref<number[]>([]);
    const stampData = ref<StampType[] | null>([]);
    const documentData = ref<DocumentType[] | null>([]);
    const defaultStampData = ref<StampTypeViewModel>({
        Id: 0,
        TypeName: '',
        Memo: '',
        UserInfoId: 0
    });
    const defaultDocumentData = ref<StampTypeViewModel>({
        Id: 0,
        TypeName: '',
        Memo: '',
        UserInfoId: 0
    });
    const stampTypeEditDialog = ref<StampTypeEditDialogConfig>({
        visible: false,
        add: null,
        edit: null,
    });
    const documentTypeEditDialog = ref<DocumentTypeEditDialogConfig>({
        visible: false,
        add: null,
        edit: null,
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });


    onMounted(async () => {
        await getStampType();
        await getDocumentType();
    });

    const getStampType = async () => {
        const url = '/api/Main/StampType';

        try {
            const response: ApiResponse<StampType[]> = await get<StampType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                stampData.value = data || [];
                selected.value.length = 0;
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const getDocumentType = async () => {
        const url = '/api/Main/DocumentType';

        try {
            const response: ApiResponse<DocumentType[]> = await get<DocumentType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                documentData.value = data || [];
                selected.value.length = 0;
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const deleteStampTypeData = async (Id: number[]) => {
        const url = '/api/Main/StampApply';
        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
                await getStampType();
            }
            else {
                openErrorDialog(`${actionMode.value}失敗！`);
            }
        }
        catch (error: any) {
            openErrorDialog(error.Message);
        }
    };

    const deleteDocumentTypeData = async (Id: number[]) => {
        const url = '/api/Main/DocumentType';
        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
                await getDocumentType();
            }
            else {
                openErrorDialog(`${actionMode.value}失敗！`);
            }
        }
        catch (error: any) {
            openErrorDialog(error.Message);
        }
    };

    const addStampType = () => {
        actionMode.value = '新增';
        stampTypeEditDialog.value.add = Object.assign({}, defaultStampData.value);
        stampTypeEditDialog.value.visible = true;
    };

    const addDocumentType = () => {
        actionMode.value = '新增';
        documentTypeEditDialog.value.add = Object.assign({}, defaultDocumentData.value);
        documentTypeEditDialog.value.visible = true;
    };

    const deleteMulti = (selected: any[]) => {
        if (selected.length > 0) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = selected.map(i => i.Id);
            deleteDialog.value.visible = true;
        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            if (isStamp.value) {
                deleteStampTypeData(Id);
            }
            else {
                deleteDocumentTypeData(Id);
            }
        }
    };

    const deleteStampTypeResult = (Id: number) => {
        if (Id) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = [Id];
            isStamp.value = true;
            deleteDialog.value.visible = true;
        }
    };

    const deleteDocumentTypeResult = (Id: number) => {
        if (Id) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = [Id];
            isStamp.value = false;
            deleteDialog.value.visible = true;
        }
    };
  
    const documentTypeDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await getStampType();
            await getDocumentType();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const stampTypeDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await getStampType();
            await getDocumentType();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const selectedStampTypeResult = (select: any) => {
        selected.value = select;
        isStamp.value = true;
    };

    const selectedDocumentpTypeResult = (select: any) => {
        selected.value = select;
        isStamp.value = false;
    };

    const openSuccessDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '成功';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-check-circle-outline',
            color: 'success',
        };
    }

    const openErrorDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '失敗';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-alert-circle-outline',
            color: 'error',
        };
    }
</script>
