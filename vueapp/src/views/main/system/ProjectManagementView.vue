<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-row>
                <v-col cols="3">
                    <div class="font-weight-bold">申請日期(起)</div>
                    <v-text-field v-model="DateS"
                                  type="date"
                                  density="compact"
                                  variant="outlined"
                                  clearable>
                    </v-text-field>
                </v-col>
                <v-col cols="3">
                    <div class="font-weight-bold">申請日期(迄)</div>
                    <v-text-field v-model="DateE"
                                  type="date"
                                  density="compact"
                                  variant="outlined"
                                  clearable>
                    </v-text-field>
                </v-col>
                <v-col cols="3">
                    <div class="font-weight-bold">使用次數(以下)</div>
                    <v-select v-model="UseCount"
                              :items="paymentItems"
                              item-title="text"
                              item-value="value"
                              density="compact"
                              variant="outlined"
                              single-line></v-select>
                </v-col>
                <v-col cols="3">
                    <div class="font-weight-bold">關鍵字</div>
                    <v-text-field v-model="Keywords"
                                  placeholder="名字"
                                  variant="outlined"
                                  density="compact"
                                  color="secondary">
                    </v-text-field>
                </v-col>
            </v-row>
            <div class="d-flex align-center gap-2 mt-5">
                <v-btn prepend-icon="mdi-magnify" color="primary" @click="searchItem" :loading="loading">
                    查詢
                </v-btn>
                <v-btn v-permission="[63]" prepend-icon="mdi-plus" color="secondary" @click="addProjectManagement">
                    新增
                </v-btn>
                <v-btn v-permission="[66]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                    匯出
                </v-btn>

                <v-spacer></v-spacer>
                <div v-if="selected.length > 0">
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[65]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiProjectManagement(selected)">
                        刪除
                    </v-btn>
                </div>
            </div>


            <v-card class="custom-outlined-card mt-8">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="projectManagementData"
                              item-value="Id"
                              :sort-by="[{ key: 'CreateDate', order: 'desc' }]"
                              return-object
                              show-select>
                    <template v-slot:item.CreateDate="{ value }">
                        <td>{{formatDateToString(value,{ pattern: 'YYYY-MM-DD' })}}</td>
                    </template>
                    <template v-slot:item.Action="{ item }">
                        <v-icon v-permission="[64]" color="primary" @click="editProjectManagement(item)">mdi-lead-pencil</v-icon>
                        <v-icon v-permission="[65]" color="primary" @click="deleteProjectManagement(item.Id)">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>


        <ProjectManagementEditDialog v-model="projectManagementEditDialog.visible" @result="projectManagementDialogResult" :add="projectManagementEditDialog.add" :edit="projectManagementEditDialog.edit" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type ProjectManagement,type ProjectManagementQueryViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { type ProjectManagementEditDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForTableType } from '@/utils/conversionUtils';

    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import ProjectManagementEditDialog from '@/components/main/system/ProjectManagementEditDialog.vue';


    const actionMode = ref('');
    const selected = ref<number[]>([]);
    const loading = ref(false);
    const Keywords = ref('');
    const UseCount = ref(0);
    const DateS = ref('');
    const DateE = ref('');
    const projectManagementData = ref<ProjectManagement[] | null>([]);
    const defaultData = ref<ProjectManagement>({
        Id: 0,
        ProjectName: '',
        Memo: '',
        UserInfoId: 0
    });
    const headers = ref([
        { title: '設定人', key: 'UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '專案名稱', key: 'ProjectName', sortable: false },
        { title: '建立日期', key: 'CreateDate' },
        { title: '備註', key: 'Memo' , sortable: false},
        { title: '動作', key: 'Action', sortable: false },
    ]);
    const projectManagementEditDialog = ref<ProjectManagementEditDialogConfig>({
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
        const url = '/api/Main/ProjectManagement';
        const param : ProjectManagementQueryViewModel= {
            DateS: DateS.value,
            DateE: DateE.value,
            KeyWords: Keywords.value,
            UseCount: UseCount.value
        };

        loading.value = true;

        try {
            const response: ApiResponse<ProjectManagement[]> = await get<ProjectManagement[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                projectManagementData.value = data || [];
                selected.value.length = 0;
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/ProjectManagement';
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

    const addProjectManagement = () => {
        actionMode.value = '新增';
        projectManagementEditDialog.value.add = Object.assign({}, defaultData.value);
        projectManagementEditDialog.value.visible = true;
    };

    const editProjectManagement = (unit: ProjectManagement) => {
        actionMode.value = '更新';
        projectManagementEditDialog.value.edit = unit;
        projectManagementEditDialog.value.visible = true;
    };

    const deleteProjectManagement = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiProjectManagement = (selected: ProjectManagement[]) => {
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

    const projectManagementDialogResult = async (isSuccess: boolean) => {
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
