<template>
    <v-container>
        <v-row justify="end">
            <v-col cols="auto">
                <v-btn class="mb-10 mt-1" prepend-icon="mdi-plus" color="secondary" @click="addLeaveDaysRule">
                    ADDNEW
                </v-btn>
            </v-col>
        </v-row>

        <v-card>
            <v-table class="sample-table">
                <thead>
                    <tr>
                        <th>假別</th>
                        <th>說明</th>
                        <th>給薪標準</th>
                        <th>可預支</th>
                        <th>更新時間</th>
                        <th>動作</th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="(item,index) in takeLeaveDaysRuleData" :key="item.Id" v-bind:class="{'table-subColor':index % 2 == 1}">
                        <td>
                            <h6 class="text-subtitle-1">{{item.TakeLeaveType.TypeName}}</h6>
                        </td>
                        <td>
                            <h6 class="text-subtitle-1">{{item.Description}}</h6>
                        </td>
                        <td>
                            <h6 class="text-subtitle-1">{{item.SalaryStandard}}</h6>
                        </td>
                        <td>
                            <h6 class="text-subtitle-1">{{item.AdvanceLeave}}</h6>
                        </td>
                        <td>
                            <h6 class="text-subtitle-1"> {{formatDateToString(item.EditDate,{ pattern: 'YYYY-MM-DD' })}}</h6>
                        </td>
                        <td class="justify-center">
                            <v-tooltip location="top">
                                <template v-slot:activator="{ props }">
                                    <v-icon v-bind="props" @click="editLeaveDaysRule(item)">
                                        mdi-account-edit
                                    </v-icon>
                                </template>
                                <span>編輯</span>
                            </v-tooltip>
                            <v-tooltip location="top">
                                <template v-slot:activator="{ props }">
                                    <v-icon v-bind="props" @click="deleteLeaveDaysRule(item.Id)">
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
        <TakeLeaveDaysRuleEditDialog v-model="leaveDaysRuleEditDialog.visible" @result="leaveDaysRuleDialogResult" :add="leaveDaysRuleEditDialog.add" :edit="leaveDaysRuleEditDialog.edit" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </v-container>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type  TakeLeaveDaysRuleEditDialogConfig,type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { type TakeLeaveDaysRule, type TakeLeaveType, type DeleteViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import DeleteDialog from '@/components/DeleteDialog.vue'
    import MessageDialog from '@/components/MessageDialog.vue';
    import TakeLeaveDaysRuleEditDialog from '@/components/main/system/TakeLeaveDaysRuleEditDialog.vue'


    const actionMode = ref('');
    const takeLeaveDaysRuleData = ref<TakeLeaveDaysRule[] | null>([]);
    const defaultData = ref<TakeLeaveDaysRule>({
        Id: 0,
        Days: 0,
        Hours: 0,
        Description: '',
        SalaryStandard: '',
        AdvanceLeave: '',
        EditDate: '',
        Memo:'',
        TakeLeaveTypeId: 0,
        TakeLeaveType: {
            Id: 0,  
            TypeName: ''  
        }
    });
    const leaveDaysRuleEditDialog = ref<TakeLeaveDaysRuleEditDialogConfig>({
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
        const url = '/api/Main/TakeLeaveDaysRule';

        try {
            const response: ApiResponse<TakeLeaveDaysRule[]> = await get<TakeLeaveDaysRule[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                takeLeaveDaysRuleData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/TakeLeaveDaysRule';
        const param : DeleteViewModel = {
            Id: Id
        }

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

    const addLeaveDaysRule = () => {
        actionMode.value = '新增';
        leaveDaysRuleEditDialog.value.add = Object.assign({}, defaultData.value);
        leaveDaysRuleEditDialog.value.visible = true;
    };

    const editLeaveDaysRule = (leave: TakeLeaveDaysRule) => {
        actionMode.value = '更新';
        leaveDaysRuleEditDialog.value.edit = leave;
        leaveDaysRuleEditDialog.value.visible = true;
    };

    const deleteLeaveDaysRule = (Id: number) => {
        actionMode.value = '刪除';
         deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const leaveDaysRuleDialogResult = async (isSuccess: boolean) => {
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
