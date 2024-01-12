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
                                  color="secondary">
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
                    <v-btn prepend-icon="mdi-export-variant" color="secondary" @click="">
                        匯出
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn prepend-icon="mdi-plus" color="secondary" @click="addCooperationUnit">
                        新增
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-else>
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiCooperationUnit(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>


            <v-card class="custom-outlined-card mt-5" variant="outlined">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="cooperationUnitData"
                              item-value="Id"
                              :sort-by="[{ key: 'TakeLeaveDateS', order: 'desc' }]"
                              return-object
                              show-select>
                    <template v-slot:item.Status="{ value }">
                        <v-chip :color="getColor(value)"> {{ displayNameForTableType(value.toString()) }} </v-chip>
                    </template>
                    <template v-slot:item.Action="{ item }">
                        <v-icon color="primary" @click="editCooperationUnit(item)">
                            mdi-lead-pencil
                        </v-icon>
                        <v-icon color="primary" @click="deleteCooperationUnit(item.Id)">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>


        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <CooperationUnitEditDialog v-model="cooperationUnitEditDialog.visible" @result="cooperationUnitDialogResult" :add="cooperationUnitEditDialog.add" :edit="cooperationUnitEditDialog.edit" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type CooperationUnitEditDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { type CooperationUnit, type DeleteViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForTableType } from '@/utils/conversionUtils';
    import BaseCard from "@/components/BaseCard.vue";
    import DeleteDialog from '@/components/DeleteDialog.vue'
    import MessageDialog from '@/components/MessageDialog.vue';
    import CooperationUnitEditDialog from '@/components/main/system/CooperationUnitEditDialog.vue'


    const selected = ref([]);
    const loading = ref(false);
    const keywords = ref('');
    const actionMode = ref('');
    const cooperationUnitData = ref<CooperationUnit[] | null>([]);
    const defaultData = ref<CooperationUnit>({
        Id: 0,
        UnitName: '',
        Status: ''
    });
    const headers = ref([
        { title: '單位名稱', key: 'UnitName', align: 'start', sortable: false },
        { title: '狀態', key: 'Status' },
        { title: '動作', key: 'Action', sortable: false },
    ]);
    const cooperationUnitEditDialog = ref<CooperationUnitEditDialogConfig>({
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
        const url = '/api/Main/CooperationUnit';
        const param = { KeyWords: keywords.value };

        loading.value = true;

        try {
            const response: ApiResponse<CooperationUnit[]> = await get<CooperationUnit[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                cooperationUnitData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/CooperationUnit';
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

    const addCooperationUnit = () => {
        actionMode.value = '新增';
        cooperationUnitEditDialog.value.add = Object.assign({}, defaultData.value);
        cooperationUnitEditDialog.value.visible = true;
    };

    const editCooperationUnit = (unit: CooperationUnit) => {
        actionMode.value = '更新';
        cooperationUnitEditDialog.value.edit = unit;
        cooperationUnitEditDialog.value.visible = true;
    };

    const deleteCooperationUnit = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiCooperationUnit = (selected: CooperationUnit[]) => {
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

    const cooperationUnitDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog(`${actionMode.value}成功！`);
            await searchItem();
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const getColor = (status: boolean) => {
        if (status) return 'green'
        else return 'red'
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
