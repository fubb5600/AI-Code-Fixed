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

                <v-spacer></v-spacer>
                <div v-if="selected.length > 0">
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[58]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiGroup(selected)">
                        刪除
                    </v-btn>
                </div>
            </div>


            <v-card class="custom-outlined-card mt-8">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="groupData"
                              item-value="Id"
                              return-object
                              show-select>
                    <template v-slot:item.Status="{ value }">
                        <v-chip :color="getColor(value)"> {{ displayNameForTableType(value.toString()) }} </v-chip>
                    </template>
                    <template v-slot:item.CreateDate="{ value }">
                        <td>{{ formatDateToString(value,{ pattern: 'YYYY-MM-DD' }) }}</td>
                    </template>
                    <template v-slot:item.Action="{ item }">
                        <v-icon v-permission="[57]" color="primary" @click="editGroup(item)">mdi-lead-pencil</v-icon>
                        <v-icon v-permission="[58]" color="primary" @click="deleteGroup(item.Id)">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>


        <AuthorityEditDialog v-model="authorityEditDialog.visible" @result="authorityDialogResult" :edit="authorityEditDialog.edit" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type Group, type DeleteViewModel } from '@/types/apiInterface';
    import { type GroupEditDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForTableType } from '@/utils/conversionUtils';

    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import AuthorityEditDialog from '@/components/main/system/AuthorityEditDialog.vue';


    const actionMode = ref('');
    const selected = ref<number[]>([]);
    const loading = ref(false);
    const groupData = ref<Group[] | null>([]);
    const defaultData = ref<Group>({
        Id: 0,
        GroupName: '',
        Authority: null
    });
    const headers = ref([
        { title: '群組名稱', key: 'GroupName', align: 'start', sortable: false },     
        { title: '動作', key: 'Action', sortable: false, align: 'center' },
    ]);
    const authorityEditDialog = ref<GroupEditDialogConfig>({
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
        const url = '/api/Main/Group';

        loading.value = true;

        try {
            const response: ApiResponse<Group[]> = await get<Group[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                groupData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/Group';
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

    const addGroup = () => {
        actionMode.value = '新增';
        authorityEditDialog.value.add = Object.assign({}, defaultData.value);
        authorityEditDialog.value.visible = true;
    };

    const editGroup = (group: Group) => {
        actionMode.value = '更新';
        authorityEditDialog.value.edit = group;
        authorityEditDialog.value.visible = true;
    };

    const deleteGroup = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiGroup = (selected: Group[]) => {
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

    const authorityDialogResult = async (isSuccess: boolean) => {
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
