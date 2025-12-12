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
                                              color="secondary">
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
                                    <SearchCard v-model="searchCard" @result="searchResult" />

                                    <v-col cols="4">
                                        <div class="font-weight-bold">請假類別</div>
                                        <v-select v-model="leaveType"
                                                  :items="leaveItems"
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


            <v-row justify="space-between" align="center">
                <v-col cols="auto">
                    <div class="font-weight">
                        {{remark}}
                    </div>
                </v-col>

                <v-col cols="auto" v-if="selected.length == 0">
                    <div class="d-flex align-center">
                        <v-btn v-permission="[12]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                            匯出
                        </v-btn>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <v-btn v-permission="[9]" prepend-icon="mdi-plus" color="secondary" @click="addTakeLeave">
                            新增
                        </v-btn>
                    </div>
                </v-col>

                <v-col cols="auto" v-else>
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[11]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiTakeLeave(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>


            <v-card class="custom-outlined-card mt-5" variant="outlined">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="leaveData"
                              item-value="Id"
                              :sort-by="[{ key: 'TakeLeaveDateS', order: 'desc' }]"
                              return-object
                              show-select
                              item-selectable="selectable">
                    <template v-slot:item.CreateDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.TakeLeaveDateS="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.TakeLeaveDateE="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.ApprovalStatus="{ item }">
                        <!--<td><v-btn v-permission="[13]" :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item,'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="editApproval(item, 'takeApprovalStatus')"></v-btn></td>-->   
                        <td>
                            <div v-if="getRoleTemplate ()">
                                <span :class="{'text-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true,'text-error': bindApproval(item, 'style', 'ApprovalStatus') === false}">{{ bindApproval(item, 'text', 'ApprovalStatus') }}</span>
                            </div>
                            <div v-else>
                                <v-btn v-permission="[13]" :class="{'bg-secondary': bindApproval(item, 'style', 'ApprovalStatus') === true, 'bg-error': bindApproval(item, 'style', 'ApprovalStatus') === false}" style="word-break: keep-all;" v-html="bindApproval(item, 'text', 'ApprovalStatus')" @click="item.ApprovalStatus== null ? editApproval(item, 'takeApprovalStatus') : null"></v-btn>
                            </div>
                        </td>
                    </template>
                    <template v-slot:item.Action="{ item }">
                        <v-icon v-permission="[10]" color="primary" @click="item.ApprovalStatus== null ? editTakeLeave(item) : null"> mdi-lead-pencil </v-icon>
                        <v-icon v-permission="[11]" color="primary" @click="item.ApprovalStatus== null ? deleteTakeLeave(item.Id) : null">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>


        <ApprovalDialog v-model="approvalDialog.visible" @result="approvalDialogResult" :title="approvalDialog.title" :content="approvalDialog.content" :kind="approvalDialog.kind" :func="approvalDialog.func" :param="approvalDialog.id" />
        <TakeLeaveEditDialog v-model="leaveEditDialog.visible" @result="leaveDialogResult" :add="leaveEditDialog.add" :edit="leaveEditDialog.edit" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>

<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { useStore } from 'vuex';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type TakeLeaveEditDialoConfig, type MessageDialogConfig, type DeleteDialogConfig, type ApprovalDialogConfig } from '@/types/vueInterface';
    import { type TakeLeave, type TakeLeaveQueryViewModel, type TakeLeaveType, type TakeLeaveViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import BaseCard from '@/components/BaseCard.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import SearchCard from '@/components/SearchCard.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import TakeLeaveEditDialog from '@/components/main/attendance/TakeLeaveEditDialog.vue';
    import ApprovalDialog from '@/components/ApprovalDialog.vue';


    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const remark = ref('');
    const store = useStore();
    const actionMode = ref('');
    const keywords = ref('');
    const show = ref(false);
    const selected = ref([]);
    const leaveType = ref(0);
    const leaveItems = ref<SelectedOption[]>([]);
    const leaveData = ref<TakeLeave[] | null>([]);
    const defaultData = ref<TakeLeaveViewModel>({
        Id: 0,
        TakeLeaveDateS: '',
        TSimeS: '',
        TSimeE: '',
        TakeLeaveDateE: '',
        TEimeS: '',
        TEimeE: '',
        Memo: '',
        TakeLeaveTypeId: 0,
        FileName: '',
        UploadDate: '',
        Path: ''
    });
    const headers = ref([
        { title: '登錄日期', key: 'CreateDate' },
        { title: '人員', key: 'UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '請假時間(起)', key: 'TakeLeaveDateS' },
        { title: '請假時間(迄)', key: 'TakeLeaveDateE' },
        { title: '合計時間(小時)', key: 'TotalHours', sortable: false },
        { title: '假別', key: 'TakeLeaveType.TypeName', sortable: false },
        { title: '備註', key: 'Memo', sortable: false },
        { title: '簽核狀態', key: 'ApprovalStatus' },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
    const leaveEditDialog = ref<TakeLeaveEditDialoConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const approvalDialog = ref<ApprovalDialogConfig>({
        visible: false,
        id: 0,
        title: '',
        content: '',
        kind: '',
        func: ''
    });
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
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

    onMounted(async () => {
        await getTakeLeaveType();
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

    const getTakeLeaveType = async () => {
        const url = '/api/Main/TakeLeaveType';

        try {
            const response: ApiResponse<TakeLeaveType[]> = await get<TakeLeaveType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TypeName,
                        value: item.Id,
                    }));
                    leaveItems.value = [{ text: '不限', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const searchItem = async () => {
        const url = '/api/Main/TakeLeave';
        const param: TakeLeaveQueryViewModel = {
            DateS: searchCard.value.sDateS,
            DateE: searchCard.value.sDateE,
            UserInfoId: searchCard.value.sUser,
            TimePeriod: searchCard.value.sTimePeriord,
            TakeLeaveTypeId: leaveType.value,
            KeyWords: keywords.value
        };

        try {
            const response: ApiResponse<TakeLeaveResponse> = await get<TakeLeaveResponse>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data.Data;
                leaveData.value = (data || []).map(item => ({
                    ...item,
                    selectable: item.ApprovalStatus == null ? true : false
                }));
                remark.value = response.Data.Remark;
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/TakeLeave';
        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
                selected.value = [];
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

    const addTakeLeave =  () => {
        actionMode.value = '新增';
        leaveEditDialog.value.add = JSON.parse(JSON.stringify(defaultData.value));// Object.assign({}, defaultData.value);
        leaveEditDialog.value.edit = null;
        leaveEditDialog.value.visible = true;
    };

    const editTakeLeave = (takeLeave: TakeLeave) => {
        actionMode.value = '更新';
        leaveEditDialog.value.add = null;
        leaveEditDialog.value.edit = JSON.parse(JSON.stringify(takeLeave));
        leaveEditDialog.value.visible = true;
    };

    const editApproval = (item: TakeLeave, kind: string) => {
        approvalDialog.value.title = '請假審核表';
        approvalDialog.value.func = 'TakeLeave';
        approvalDialog.value.id = item.Id;
        approvalDialog.value.content = item.ApprovalContent;
        approvalDialog.value.kind = kind;
        approvalDialog.value.visible = true;
    };

    const deleteTakeLeave = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiTakeLeave = (selected: TakeLeave[]) => {
        if (selected.length > 0) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = selected.map(i => i.Id);
            deleteDialog.value.visible = true;
        }
    };

    const searchResult = async (condition: any) => {
        if (condition) {
            searchCard.value = condition;
        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const leaveDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog(`${actionMode.value}成功！`);
            await searchItem();
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const approvalDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog('審核成功！');
            await searchItem();
        }
        else {
            openErrorDialog('審核失敗！');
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
                    return '已簽核';
                }
                else if (Status == false) {
                    return '';
                }
                else {
                    if (Number(store.state.Role) === 3) {
                        return '未簽核';
                    }
                    else {
                        return '審核';
                    }
                }
                break;

            default:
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

