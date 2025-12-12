<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-row>
                <v-col cols="4" class="me-auto">
                    <v-text-field v-model="keywords"
                                  label="關鍵字查詢"
                                  variant="outlined"
                                  density="compact"
                                  single-line
                                  color="secondary"
                                  clearable>
                        <template v-slot:prepend-inner>
                            <v-tooltip location="bottom">
                                <template v-slot:activator="{ props }">
                                    <v-icon v-bind="props"
                                            icon="mdi-magnify" @click="searchItem" :loading="loading"></v-icon>
                                </template>
                                查詢
                            </v-tooltip>
                            <v-divider class="ms-3" inset vertical></v-divider>
                        </template>
                    </v-text-field>
                </v-col>


                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn v-permission="[51]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                        匯出
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn v-permission="[48]" prepend-icon="mdi-plus" color="secondary" @click="addAnnouncePublish">
                        新增
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-else>
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[50]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiAnnouncePublish(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>

            <v-card class="custom-outlined-card mt-5" variant="outlined">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="announcePublishData"
                              item-value="Id"
                              :sort-by="[{ key: 'AnnounceDate', order: 'desc' }]"
                              return-object
                              show-select>
                    <template v-slot:item.AnnounceDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.ExpirDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.Action="{ item }">
                        <v-icon v-permission="[49]" color="primary" @click="editAnnouncePublish(item)"> mdi-lead-pencil</v-icon>
                        <v-icon v-permission="[50]" color="primary" @click="deleteAnnouncePublish(item.Id)">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>


        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <AnnouncePublishEditDialog v-model="announcePublishEditDialog.visible" @result="announcePublishDialogResult" :add="announcePublishEditDialog.add" :edit="announcePublishEditDialog.edit" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type AnnouncePublishEditDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { type AnnouncePublish, type AnnouncePublishViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import BaseCard from "@/components/BaseCard.vue";
    import DeleteDialog from '@/components/DeleteDialog.vue'
    import MessageDialog from '@/components/MessageDialog.vue';
    import AnnouncePublishEditDialog from '@/components/main/system/AnnouncePublishEditDialog.vue'


    const selected = ref([]);
    const loading = ref(false);
    const keywords = ref('');
    const actionMode = ref('');
    const announcePublishData = ref<AnnouncePublish[] | null>([]);
    const defaultData = ref<AnnouncePublishViewModel>({
        Id: 0,
        ExpirDate: '',
        Subject: '',
        PublishContent: '',
        AnnounceDate:''
    });
    const headers = ref([
        { title: '主旨', key: 'Subject', align: 'start', sortable: false },
        { title: '發布日期', key: 'AnnounceDate' },
        { title: '截止日期', key: 'ExpirDate' },
        { title: '動作', key: 'Action', sortable: false }
    ]);
    const announcePublishEditDialog = ref<AnnouncePublishEditDialogConfig>({
        visible: false,
        add: null,
        edit: null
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
        await searchItem();
    });

    const searchItem = async () => {
        const url = '/api/Main/AnnouncePublish';
        const param = { KeyWords: keywords.value };

        loading.value = true;

        try {
            const response: ApiResponse<AnnouncePublish[]> = await get<AnnouncePublish[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                announcePublishData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/AnnouncePublish';
        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
                await searchItem();
            }
            else {
                openErrorDialog(`${actionMode.value}失敗！`);
            }
        }
        catch (error: any) {
            openErrorDialog(error.Message);
        }
    };

    const addAnnouncePublish = () => {
        actionMode.value = '新增';
        announcePublishEditDialog.value.add = Object.assign({}, defaultData.value);
        announcePublishEditDialog.value.visible = true;
    };

    const editAnnouncePublish = (publish: AnnouncePublish) => {
        actionMode.value = '更新';
        announcePublishEditDialog.value.edit = publish;
        announcePublishEditDialog.value.visible = true;
    };

    const deleteAnnouncePublish = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiAnnouncePublish = (selected: AnnouncePublish[]) => {
        if (selected.length > 0) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = selected.map(i => i.Id);
            deleteDialog.value.visible = true;
        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const announcePublishDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog(`${actionMode.value}成功！`);
            await searchItem();
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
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
