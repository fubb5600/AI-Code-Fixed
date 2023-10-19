<template>
    <BaseCard heading="外勤登錄管理">
        <v-card class="custom-outlined-card mb-10" variant="outlined">
            <v-container>
                <v-card-item>
                    <v-row>
                        <SearchConditionCard v-model="searchCondition" @result="searchResult" />

                        <v-col cols="4">
                            <div class="text-subtitle-2 font-weight-black mb-1">外勤地點</div>
                            <v-autocomplete v-model="cooperationUnit"
                                            :items="unitItems"
                                            item-title="text"
                                            item-value="value"
                                            density="compact"
                                            variant="solo">
                            </v-autocomplete>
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
                           @click="addFieldWork">
                        ADD NEW
                    </v-btn>
                    <v-btn color="accent"
                           @click="">
                        EXPORT
                    </v-btn>
                </v-card-action>
            </v-container>
        </v-card>


        <v-data-table :headers="fieldHeaders" :items="fieldData" class="elevation-1"
                      :sort-by="[{ key: 'FieldWorkDate', order: 'desc' }]">
            <template v-slot:body="{ items }">
                <tr v-for="item in items" :key="item.raw.Id">
                    <td>{{item.raw.UserInfo.EnglishName}}</td>
                    <td>{{formatDateToString(item.raw.FieldWorkDateS,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    <td>{{formatDateToString(item.raw.FieldWorkDateE,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    <td>{{item.raw.CooperationUnit.UnitName}}</td>
                    <td>{{item.raw.Memo}}</td>
                    <td>{{formatDateToString(item.raw.EditDate,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    <td>
                        <v-tooltip location="top">
                            <template v-slot:activator="{ props }">
                                <v-icon v-bind="props" @click="editFieldWork(item.raw)">
                                    mdi-lead-pencil
                                </v-icon>
                            </template>
                            <span>編輯</span>
                        </v-tooltip>
                        <v-tooltip location="top">
                            <template v-slot:activator="{ props }">
                                <v-icon v-bind="props" @click="deleteFieldWork(item.raw.Id)">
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
        <FieldWorkEditDialog v-model="fieldEditDialog.visible" @result="fieldDialogResult" :addFieldWork="fieldEditDialog.addField" :editFieldWork="fieldEditDialog.editField" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type FieldWorkEditDialoConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { type FieldWork, type FieldWorkQueryViewModel, type FieldWorkViewModel, type CooperationUnit } from '@/types/apiInterface';
    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import { formatDateToString } from '@/utils/momentUtils';
    import SearchConditionCard from '@/components/SearchConditionCard.vue'
    import FieldWorkEditDialog from '@/components/main/field/FieldWorkEditDialog.vue'
    import DeleteDialog from '@/components/DeleteDialog.vue'

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const cooperationUnit = ref(0);
    const unitItems = ref<SelectedOption[]>([]);
    const fieldData = ref<FieldWork[] | null>([]);
    const defaultData = ref<FieldWorkViewModel>({
        Id: 0,
        FieldWorkDate: '',
        TimeS: '',
        TimeE:'',
        Memo: '',
        CooperationUnitId: 0,
    });
    const fieldHeaders = ref([
        { title: '人員', key: 'UserName', align: 'start', sortable: false },
        { title: '外勤日期(起)', key: 'FieldWorkDateS' },
        { title: '外勤日期(迄)', key: 'FieldWorkDateE' },
        { title: '地點', key: 'CooperationUnit' },
        { title: '勤務說明', key: 'Memo', sortable: false },
        { title: '編輯日期', key: 'EditDate' },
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
    const fieldEditDialog = ref<FieldWorkEditDialoConfig>({
        visible: false,
        addField: null,
        editField: null,
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: 0
    });
    const actionMode = ref('');

    onMounted(async () => {
        await getCooperationUnit();
        await searchItem();
    });

    const getCooperationUnit = async () => {
        const url = '/api/Main/system/CooperationUnit';

        try {
            const response: ApiResponse<CooperationUnit[]> = await get<CooperationUnit[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.UnitName,
                        value: item.Id,
                    }));
                    unitItems.value = [{ text: '全部', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const searchItem = async () => {
        const url = '/api/Main/field/FieldWork';
        const param: FieldWorkQueryViewModel = {
            DateS: searchCondition.value.sDateS,
            DateE: searchCondition.value.sDateE,
            UserInfoId: searchCondition.value.sUser,
            TimePeriod: searchCondition.value.sTimePeriord,
            CooperationUnitId: cooperationUnit.value
        };

        try {
            const response: ApiResponse<FieldWork[]> = await get<FieldWork[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                fieldData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const deleteData = async (userInfoId: number) => {
        const url = '/api/Main/field/FieldWork';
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

    const addFieldWork = () => {
        actionMode.value = '新增';
        fieldEditDialog.value.addField = Object.assign({}, defaultData.value);
        fieldEditDialog.value.visible = true;
    };

    const editFieldWork = (fieldWork: FieldWork) => {
        actionMode.value = '更新';
        fieldEditDialog.value.editField = fieldWork;
        fieldEditDialog.value.visible = true;
    };

    const deleteFieldWork = (Id: number) => {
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

    const fieldDialogResult = async (isSuccess: boolean) => {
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