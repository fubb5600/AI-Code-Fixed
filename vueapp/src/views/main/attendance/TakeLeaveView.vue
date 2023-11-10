<template>
    <BaseCard heading="請假登錄管理">
        <v-card class="custom-outlined-card mb-10" variant="outlined">
            <v-container>
                <v-card-item>
                    <v-row>
                        <SearchConditionCard v-model="searchCondition" @result="searchResult" />

                        <v-col cols="4">
                            <div class="text-subtitle-2 font-weight-black mb-1">請假類別</div>
                            <v-select v-model="leaveType"
                                      :items="leaveItems"
                                      item-title="text"
                                      item-value="value"
                                      density="compact"
                                      variant="solo">
                            </v-select>
                        </v-col>
                    </v-row>
                </v-card-item>
                <v-card-action class="d-flex gap-2 justify-center">
                    <v-btn prepend-icon="mdi-magnify"
                           color="primary"
                           @click="searchItem">
                        SEARCH
                    </v-btn>
                    <v-btn color="secondary"
                           @click="addTakeLeave">
                        ADD NEW
                    </v-btn>
                    <v-btn color="accent"
                           @click="">
                        EXPORT
                    </v-btn>
                </v-card-action>
            </v-container>
        </v-card>


        <v-data-table :headers="leaveHeaders" :items="leaveData" class="elevation-1"
                      :sort-by="[{ key: 'TakeLeaveDateS', order: 'desc' }]">
            <template v-slot:body="{ items }">
                <tr v-for="item in items" :key="item.raw.Id">
                    <td>{{item.raw.UserInfo.EnglishName}}</td>
                    <td>{{formatDateToString(item.raw.TakeLeaveDateS,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    <td>{{formatDateToString(item.raw.TakeLeaveDateE,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    <td>{{item.raw.TotalHours}}</td>
                    <td>{{item.raw.TakeLeaveDaysRule != null ?item.raw.TakeLeaveDaysRule.TakeLeaveType.TypeName : ''}}</td>
                    <td>{{item.raw.Memo}}</td>
                    <td>{{formatDateToString(item.raw.CreateDate,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    <td>
                        <v-tooltip location="top">
                            <template v-slot:activator="{ props }">
                                <v-icon v-bind="props" @click="editTakeLeave(item.raw)">
                                    mdi-lead-pencil
                                </v-icon>
                            </template>
                            <span>編輯</span>
                        </v-tooltip>
                        <v-tooltip location="top">
                            <template v-slot:activator="{ props }">
                                <v-icon v-bind="props" @click="deleteTakeLeave(item.raw.Id)">
                                    mdi-delete
                                </v-icon>
                            </template>
                            <span>刪除</span>
                        </v-tooltip>
                    </td>
                </tr>
            </template>
        </v-data-table>


        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <TakeLeaveEditDialog v-model="leaveEditDialog.visible" @result="leaveDialogResult" :addTakeLeave="leaveEditDialog.add" :editTakeLeave="leaveEditDialog.edit"/>
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del,type ApiResponse } from '@/services/api';
    import { type TakeLeaveEditDialoConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { type TakeLeave, type TakeLeaveQueryViewModel, type TakeLeaveDaysRule, type TakeLeaveViewModel } from '@/types/apiInterface';
    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import { formatDateToString } from '@/utils/momentUtils';
    import SearchConditionCard from '@/components/SearchConditionCard.vue'
    import TakeLeaveEditDialog from '@/components/main/attendance/TakeLeaveEditDialog.vue'
    import DeleteDialog from '@/components/DeleteDialog.vue'

    interface SelectedOption {
        text: string;
        value: number | null;
    }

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
    });
    const leaveHeaders = ref([
        { title: '人員', key: 'UserName', align: 'start', sortable: false },
        { title: '請假時間(起)', key: 'TakeLeaveDateS' },
        { title: '請假時間(迄)', key: 'TakeLeaveDateE' },
        { title: '合計(小時)', key: 'TotalHours', sortable: false },
        { title: '假別', key: 'TakeLeaveType' },
        { title: '請假備註', key: 'Memo', sortable: false },
        { title: '建立時間', key: 'CreateDate' },
        { title: '動作', key: 'Action', sortable: false }
    ]);
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
    const searchCondition = ref({
        sDateS: '',
        sDateE: '',
        sUser: 0,
        sTimePeriord: '',
    });
    const leaveEditDialog = ref<TakeLeaveEditDialoConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: 0
    });
    const actionMode = ref('');

    onMounted(async () => {
        await getTakeLeaveDaysRule();
        await searchItem();
    });

    const getTakeLeaveDaysRule = async () => {
        const url = '/api/Main/TakeLeaveDaysRule';

        try {
            const response: ApiResponse<TakeLeaveDaysRule[]> = await get<TakeLeaveDaysRule[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TakeLeaveType.TypeName,
                        value: item.Id,
                    }));
                    leaveItems.value = [{ text: '請選擇假別', value: 0 }, ...options];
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
            DateS: searchCondition.value.sDateS,
            DateE: searchCondition.value.sDateE,
            UserInfoId: searchCondition.value.sUser,
            TimePeriod: searchCondition.value.sTimePeriord,
            TakeLeaveTypeId: leaveType.value
        };

        try {
            const response: ApiResponse<TakeLeave[]> = await get<TakeLeave[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                leaveData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };
   
    const deleteData = async (userInfoId: number) => {
        const url = '/api/Main/attendance/TakeLeave';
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

    const addTakeLeave = () => {
        actionMode.value = '新增';
        leaveEditDialog.value.add = Object.assign({}, defaultData.value);
        leaveEditDialog.value.visible = true;
    };

    const editTakeLeave = (takeLeave: TakeLeave) => {
        actionMode.value = '更新';
        leaveEditDialog.value.edit = takeLeave;
        leaveEditDialog.value.visible = true;
    };

    const deleteTakeLeave = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = Id;
        deleteDialog.value.visible = true;
    };

    const searchResult = async (condition: any) => {
        if (condition) {
            searchCondition.value = condition;
        }
    };

    const deleteDialogResult = async (userInfoId: number) => {
        if (userInfoId) {
            deleteData(userInfoId);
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

<style scoped>
    .custom-outlined-card {
        border: #ffff;
        border-radius: 10px !important;
        box-shadow: none !important;
        background-color: #f8f9fa;
    }
</style>