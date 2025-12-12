<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-card class="custom-outlined-card mb-10 py-5" variant="outlined">
                <v-card-item>
                    <v-row>
                        <div class="d-flex align-items-center">
                            <v-col cols="12">
                                <v-text-field class="ml-4"
                                              v-model="keywords"
                                              label="關鍵字查詢"
                                              variant="outlined"
                                              density="compact"
                                              single-line
                                              hide-details
                                              prepend-inner-icon="mdi-magnify"
                                              color="secondary"
                                              clearable>
                                </v-text-field>
                            </v-col>
                            <v-col>
                                <v-btn color="primary" @click="searchItem">查詢</v-btn>
                            </v-col>
                            <v-col>
                                <v-btn variant="text" @click="show = !show">進階查詢</v-btn>
                            </v-col>
                        </div>
                    </v-row>

                    <v-expand-transition>
                        <div v-show="show">
                            <v-divider class="mt-10" style="border-top: 1px dashed #000;"></v-divider>

                            <v-card-item class="mt-5">
                                <v-row>
                                    <SearchCard v-model="searchCard" @result="searchResult" :param="'stamp'" />

                                    <v-col cols="4">
                                        <div class="font-weight-bold">用印類別</div>
                                        <v-select v-model="stampTypeId"
                                                  :items="stampItems"
                                                  item-title="text"
                                                  item-value="value"
                                                  density="compact"
                                                  variant="outlined">
                                        </v-select>
                                    </v-col>
                                    <v-col cols="4">
                                        <div class="font-weight-bold">用印文書類別</div>
                                        <v-select v-model="documentTypeId"
                                                  :items="documentItems"
                                                  item-title="text"
                                                  item-value="value"
                                                  density="compact"
                                                  variant="outlined">
                                        </v-select>
                                    </v-col>
                                </v-row>
                            </v-card-item>
                        </div>
                    </v-expand-transition>
                </v-card-item>
            </v-card>

            <v-row justify="end">
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn v-permission="[26]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                        匯出
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn v-permission="[23]" prepend-icon="mdi-plus" color="secondary" @click="addStampApply">
                        新增
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-else>
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[25]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiStampApply(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>


            <v-card class="custom-outlined-card mt-10">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="stampApplyData"
                              item-value="Id"
                              :sort-by="[{ key: 'StampDate', order: 'desc' }]"
                              return-object
                              show-select
                              item-selectable="selectable">
                    <template v-slot:item.CreateDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.StampDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
                    </template>
                    <template v-slot:item.ApprovalStatus="{ item }">
                        <!--<td><v-btn v-permission="[27]" :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item,'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="editApproval(item, 'stampApprovalStatus')"></v-btn></td>-->
                        <td>
                            <div v-if="getRoleTemplate ()">
                                <span :class="{'text-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true,'text-error': bindApproval(item, 'style', 'ApprovalStatus') === false}">{{ bindApproval(item, 'text', 'ApprovalStatus') }}</span>
                            </div>
                            <div v-else>
                                <v-btn v-permission="[27]" :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item, 'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="item.ApprovalStatus== null ? editApproval(item, 'stampApprovalStatus') : null"></v-btn>
                            </div>
                        </td>
                    </template>
                    <template v-slot:item.Action="{ item }">
                        <div>
                            <v-icon v-permission="[70]" color="primary" @click="detailStampApply(item)">mdi-file-multiple</v-icon>
                            <v-icon v-permission="[24]" color="primary" @click="item.ApprovalStatus== null ? editStampApply(item) : null">mdi-lead-pencil</v-icon>
                            <v-icon v-permission="[25]" color="primary" @click="item.ApprovalStatus== null ? deleteStampApply(item.Id) : null">mdi-delete</v-icon>
                        </div>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>

        <StampApplyDetailDialog v-model="stampApplyDetailDialog.visible" :detail="stampApplyDetailDialog.detail"  />
        <StampApplyEditDialog v-model="stampApplyEditDialog.visible" @result="stampApplyDialogResult" :add="stampApplyEditDialog.add" :edit="stampApplyEditDialog.edit" />
        <ApprovalDialog v-model="approvalDialog.visible" @result="approvalDialogResult" :title="approvalDialog.title" :content="approvalDialog.content" :kind="approvalDialog.kind" :func="approvalDialog.func" :param="approvalDialog.id" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>



<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { useStore } from 'vuex';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type StampApplyEditDialogConfig, type StampApplyDetailDialogConfig, type DeleteDialogConfig, type MessageDialogConfig, type ApprovalDialogConfig } from '@/types/vueInterface';
    import { type StampApply, type StampApplyViewModel, type DeleteViewModel, type StampType, type DocumentType, type StampApplyQueryViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import BaseCard from "@/components/BaseCard.vue";
    import SearchCard from '@/components/SearchCard.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import ApprovalDialog from '@/components/ApprovalDialog.vue';
    import StampApplyEditDialog from '@/components/main/stamp/StampApplyEditDialog.vue';
    import StampApplyDetailDialog from '@/components/main/stamp/StampApplyDetailDialog.vue';


    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const store = useStore();
    const isManager = ref(true); // 管理者
    const show = ref(false);
    const selected = ref([]);
    const loading = ref(false);
    const keywords = ref('');
    const actionMode = ref('');
    const stampTypeId = ref(0);
    const documentTypeId = ref(0);
    const stampItems = ref<SelectedOption[]>([]);
    const documentItems = ref<SelectedOption[]>([]);
    const stampApplyData = ref<StampApply[] | null>([]);
    const defaultData = ref<StampApplyViewModel>({
        Id: 0,
        StampDate: '',
        Description: '',
        IssueNumber: '',
        ApprovalStatus: null,
        ApprovalContent: '',
        ApprovalDate: '',
        DocumentCategoryOther: '',
        UserInfoId: 0,
        StampTypeId: 0,
        DocumentTypeId: 0,
        FieldLocationId: 0,
        ApprovalPersonId: 0
    });
    const headers = ref([
        { title: '申請人', key: 'UserInfo.EnglishName', align: 'start' },
        { title: '登錄日期', key: 'CreateDate' },
        { title: '用印日期', key: 'StampDate'},
        { title: '用印文書類別', key: 'DocumentType.TypeName' },
        { title: '印章類別', key: 'StampType.TypeName' },
        { title: '用印單位', key: 'FieldLocation.UnitName' },
        { title: '發文字號', key: 'IssueNumber' },
        { title: '簽核狀態', key: 'ApprovalStatus', sortable: false },
        { title: '動作', key: 'Action', sortable: false }
    ]);
    const searchCard = ref({
        sDateS: '',
        sDateE: '',
        sUser: 0,
        sTimePeriord: '',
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
    const stampApplyEditDialog = ref<StampApplyEditDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const stampApplyDetailDialog = ref<StampApplyDetailDialogConfig>({
        visible: false,
        detail: null
    });
    const approvalDialog = ref<ApprovalDialogConfig>({
        visible: false,
        id: 0,
        title: '',
        content: '',
        kind: '',
        func: ''
    });


    onMounted(async () => {
        await getStampType();
        await getDocumentType();
        await searchItem();
    });

    const getRoleTemplate = () => {
        if (Number(store.state.Role) === 3) {
            return true;
        }
        else {
            return false;
        }
    }

    const searchItem = async () => {
        const url = '/api/Main/StampApply';
        const param: StampApplyQueryViewModel =
        {
            DateS: searchCard.value.sDateS,
            DateE: searchCard.value.sDateE,
            UserInfoId: searchCard.value.sUser,
            StampTypeId: stampTypeId.value,
            KeyWords: keywords.value
        };

        loading.value = true;

        try {

            const response: ApiResponse<StampApply[]> = await get<StampApply[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                stampApplyData.value = (data || []).map(item => ({
                    ...item,
                    selectable: item.ApprovalStatus == null ? true : false
                }));
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const getStampType = async () => {
        const url = '/api/Main/StampType';

        try {
            const response: ApiResponse<StampType[]> = await get<StampType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TypeName,
                        value: item.Id,
                    }));
                    stampItems.value = [{ text: '請選擇用印類別', value: 0 }, ...options];
                }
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
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TypeName,
                        value: item.Id,
                    }));
                    documentItems.value = [{ text: '請選擇用印文書類別', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/StampApply';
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

    const addStampApply = () => {
        actionMode.value = '新增';
        stampApplyEditDialog.value.add = Object.assign({}, defaultData.value);
        stampApplyEditDialog.value.visible = true;
    };

    const editStampApply = (stamp: StampApply) => {
        actionMode.value = '更新';
        stampApplyEditDialog.value.edit = stamp;
        stampApplyEditDialog.value.visible = true;
    };

    const detailStampApply = (stamp: StampApply) => {
        stampApplyDetailDialog.value.detail = stamp;
        stampApplyDetailDialog.value.visible = true;
    };

    const deleteStampApply = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiStampApply = (selected: StampApply[]) => {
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

    const stampApplyDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog(`${actionMode.value}成功！`);
            await searchItem();
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const searchResult = async (condition: any) => {
        if (condition) {
            searchCard.value = condition;
        }
    };

    const bindApproval = (item: any, func: any) => {
        let Status;
        Status = item.ApprovalStatus;

        let isFinish;
        if (Status == true) {
            isFinish = true;
        }
        else if (Status == false) {
            isFinish = false;
        }
        else {
            if (Number(store.state.Role) === 3) {
                isFinish = false;
            }
        }

        switch (func) {
            case 'style':
                return isFinish;
                break;

            case 'text':
                if (Status == true) {
                    return '已審核';
                }
                else if (Status == false) {
                    return '不同意';
                }
                else {
                    if (Number(store.state.Role) === 3) {
                        return '未審核';
                    }
                    else {
                        return '審核';
                    }
                }
                break;

            default:
        }
    };

    const editApproval = (item: StampApply, kind: string) => {
        approvalDialog.value.title = '用印申請審核';
        approvalDialog.value.func = 'StampApply';
        approvalDialog.value.id = item.Id;
        approvalDialog.value.content = item.ApprovalContent;
        approvalDialog.value.kind = kind;
        approvalDialog.value.visible = true;
    };

    const approvalDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            openSuccessDialog('儲存成功！');
        }
        else {
            openErrorDialog('儲存失敗！');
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
