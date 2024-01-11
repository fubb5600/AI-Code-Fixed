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
                                        <div class="font-weight-bold">外勤地點</div>
                                        <v-autocomplete v-model="cooperationUnit"
                                                        :items="unitItems"
                                                        item-title="text"
                                                        item-value="value"
                                                        density="compact"
                                                        variant="outlined"
                                                        clearable
                                                        hide-details>
                                        </v-autocomplete>
                                    </v-col>
                                </v-row>
                            </v-card-item>
                        </div>
                    </v-expand-transition>
                </v-card-item>
            </v-card>

            <v-row justify="end">
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn prepend-icon="mdi-export-variant" color="secondary" @click="">
                        匯出
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn prepend-icon="mdi-plus" color="secondary" @click="addFieldWork">
                        新增
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-else>
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiSignIn(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>


            <v-card class="custom-outlined mt-5" variant="outlined">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="fieldData"
                              item-value="Id"
                              :sort-by="[{ key: 'FieldWorkDate', order: 'desc' }]"
                              return-object
                              show-select>
                    <template v-slot:item.FieldWorkDateS="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.FieldWorkDateE="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.EditDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD HH:mm:ss' })}}</td>
                    </template>
                    <template v-slot:item.Action="{ item }">
                        <v-icon color="primary" @click="editFieldWork(item)">
                            mdi-lead-pencil
                        </v-icon>
                        <v-icon color="primary" @click="deleteFieldWork(item.Id)">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>


        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <FieldWorkEditDialog v-model="fieldEditDialog.visible" @result="fieldDialogResult" :add="fieldEditDialog.add" :edit="fieldEditDialog.edit" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type FieldWorkEditDialoConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { type FieldWork, type FieldWorkQueryViewModel, type FieldWorkViewModel, type CooperationUnit, type DeleteViewModel } from '@/types/apiInterface';
    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import { formatDateToString } from '@/utils/momentUtils';
    import SearchCard from '@/components/SearchCard.vue'
    import FieldWorkEditDialog from '@/components/main/field/FieldWorkEditDialog.vue'
    import DeleteDialog from '@/components/DeleteDialog.vue'

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const actionMode = ref('');
    const keywords = ref('');
    const cooperationUnit = ref(0);
    const show = ref(false);
    const selected = ref([]);
    const unitItems = ref<SelectedOption[]>([]);
    const fieldData = ref<FieldWork[] | null>([]);
    const defaultData = ref<FieldWorkViewModel>({
        Id: 0,
        FieldWorkDate: '',
        TimeS: '',
        TimeE: '',
        Memo: '',
        CooperationUnitId: 0,
    });
    const headers = ref([
        { title: '人員', key: 'UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '外勤日期(起)', key: 'FieldWorkDateS' },
        { title: '外勤日期(迄)', key: 'FieldWorkDateE' },
        { title: '地點', key: 'CooperationUnit.UnitName' },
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
    const searchCard = ref({
        sDateS: '',
        sDateE: '',
        sUser: 0,
        sTimePeriord: '',
    });
    const fieldEditDialog = ref<FieldWorkEditDialoConfig>({
        visible: false,
        add: null,
        edit: null,
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });
    

    onMounted(async () => {
        await getCooperationUnit();
        await searchItem();
    });

    const getCooperationUnit = async () => {
        const url = '/api/Main/CooperationUnit';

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
        const url = '/api/Main/FieldWork';
        const param: FieldWorkQueryViewModel = {
            DateS: searchCard.value.sDateS,
            DateE: searchCard.value.sDateE,
            UserInfoId: searchCard.value.sUser,
            TimePeriod: searchCard.value.sTimePeriord,
            CooperationUnitId: cooperationUnit.value,
            KeyWords: keywords.value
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

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/FieldWork';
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

    const addFieldWork = () => {
        actionMode.value = '新增';
        fieldEditDialog.value.add = Object.assign({}, defaultData.value);
        fieldEditDialog.value.visible = true;
    };

    const editFieldWork = (fieldWork: FieldWork) => {
        actionMode.value = '更新';
        fieldEditDialog.value.edit = fieldWork;
        fieldEditDialog.value.visible = true;
    };

    const deleteFieldWork = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiFieldWork = (selected: FieldWork[]) => {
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