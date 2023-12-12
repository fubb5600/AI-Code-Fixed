<template>
    <BaseCard heading="最新公告發布">
        <v-container>
            <v-row justify="end">
                <v-col cols="4">
                    <v-text-field v-model="keyWords"
                                  label="關鍵字查詢"
                                  variant="outlined"
                                  density="compact"
                                  single-line
                                  hide-details>
                        <template v-slot:prepend-inner>
                            <v-tooltip location="bottom">
                                <template v-slot:activator="{ props }">
                                    <v-icon v-bind="props"
                                            icon="mdi-magnify" @click="searchItem" :loading="loading"></v-icon>
                                </template>

                                SEARCH
                            </v-tooltip>
                            <v-divider class="ms-3" inset vertical></v-divider>
                        </template>
                    </v-text-field>
                </v-col>
                <v-col cols="auto">
                    <v-btn class="mb-10 mt-1" prepend-icon="mdi-plus" color="secondary" @click="addAnnouncePublish">
                        ADDNEW
                    </v-btn>
                </v-col>
            </v-row>

            <v-card>
                <v-table class="sample-table">
                    <thead>
                        <tr>
                            <th>公告日期</th>
                            <th>截止日期</th>
                            <th>公告主旨</th>
                            <th>動作</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="(item,index) in announcePublishData" :key="item.Id" v-bind:class="{'table-subColor':index % 2 == 1}">
                            <td>{{formatDateToString(item.AnnounceDate,{ pattern: 'YYYY-MM-DD' })}}</td>
                            <td>{{formatDateToString(item.ExpirDate,{ pattern: 'YYYY-MM-DD' })}}</td>
                            <td><h6 class="text-subtitle-1">{{item.Subject}}</h6></td>
                            <td class="justify-center">
                                <v-tooltip location="top">
                                    <template v-slot:activator="{ props }">
                                        <v-icon v-bind="props" @click="editAnnouncePublish(item)">
                                            mdi-account-edit
                                        </v-icon>
                                    </template>
                                    <span>編輯</span>
                                </v-tooltip>
                                <v-tooltip location="top">
                                    <template v-slot:activator="{ props }">
                                        <v-icon v-bind="props" @click="deleteAnnouncePublish(item.Id)">
                                            mdi-delete
                                        </v-icon>
                                    </template>
                                    <span>刪除</span>
                                </v-tooltip>
                            </td>
                        </tr>
                    </tbody>
                </v-table>
            </v-card>


            <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
            <AnnouncePublishEditDialog v-model="announcePublishEditDialog.visible" @result="announcePublishDialogResult" :add="announcePublishEditDialog.add" :edit="announcePublishEditDialog.edit" />
            <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
        </v-container>
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type AnnouncePublishEditDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { type AnnouncePublish, type AnnouncePublishViewModel, type AnnouncePublishQueryViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import BaseCard from "@/components/BaseCard.vue";
    import DeleteDialog from '@/components/DeleteDialog.vue'
    import MessageDialog from '@/components/MessageDialog.vue';
    import AnnouncePublishEditDialog from '@/components/main/system/AnnouncePublishEditDialog.vue'


    const loading = ref(false);
    const keyWords = ref('');
    const actionMode = ref('');
    const announcePublishData = ref<AnnouncePublish[] | null>([]);
    const defaultData = ref<AnnouncePublishViewModel>({
        Id: 0,
        ExpirDate: null,
        Subject: '',
        PublishContent: ''
    });
    const announcePublishEditDialog = ref<AnnouncePublishEditDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: 0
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
        const param: AnnouncePublishQueryViewModel = { KeyWords: keyWords.value };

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

    const deleteData = async (userInfoId: number) => {
        const url = '/api/Main/AnnouncePublish';
        const param = { Id: userInfoId };

        try {
            const response: ApiResponse<any> = await del<any>(url, param);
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
        deleteDialog.value.Id = Id;
        deleteDialog.value.visible = true;
    };

    const deleteDialogResult = async (id: number) => {
        if (id) {
            deleteData(id);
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
