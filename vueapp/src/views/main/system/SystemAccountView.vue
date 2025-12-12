<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-row>
                <v-col cols="4" class="me-auto">
                    <v-text-field v-model="userName"
                                  label="名字查詢"
                                  variant="outlined"
                                  density="compact"
                                  single-line
                                  color="secondary"
                                  clearable>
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
                    <v-btn v-permission="[55]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                        匯出
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn v-permission="[52]" prepend-icon="mdi-plus" color="secondary" @click="addUser">
                        新增
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-else>
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[54]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiUser(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>

            <v-card class="custom-outlined-card mt-5" variant="outlined">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="userData"
                              item-value="Id"
                              return-object
                              show-select>
                    <template v-slot:item.Status="{ value }">
                        <v-chip :color="getColor(value)"> {{ displayNameForTableType(value.toString()) }} </v-chip>
                    </template>
                    <template v-slot:item.Action="{ item }">
                        <v-icon v-permission="[53]" color="primary" @click="editUser(item)"> mdi-lead-pencil </v-icon>
                        <v-icon v-permission="[54]" color="primary" @click="deleteUser(item.Id)">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>


        <UserInfoEditDialog v-model="userEditDialog.visible" @result="userDialogResult" :add="userEditDialog.add" :edit="userEditDialog.edit" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type UserEditDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { type UserInfo, type UserInfoViewModel, type DeleteViewModel, type UserInfoQueryViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForTableType } from '@/utils/conversionUtils';

    import BaseCard from "@/components/BaseCard.vue";
    import DeleteDialog from '@/components/DeleteDialog.vue'
    import MessageDialog from '@/components/MessageDialog.vue';
    import UserInfoEditDialog from '@/components/main/system/UserInfoEditDialog.vue';


    const actionMode = ref('');
    const loading = ref(false);
    const selected = ref([]);
    const userName = ref('');
    const userData = ref<UserInfo[] | null>([]);
    const defaultData = ref<UserInfoViewModel>({
        Id: 0,
        UserName: '',
        EnglishName: '',
        Account: '',
        Password: '',
        OnBoardDate:  formatDateToString(new Date()),
        Status: false,
        GroupId: 0,
        CompanyId:0
    });
    const headers = ref([
        { title: '姓名', key: 'EnglishName', align: 'start', sortable: false },
        { title: '狀態', key: 'Status' },
        { title: '帳號(EMAIL)', key: 'Account', sortable: false },
        { title: '群組', key: 'Group.GroupName' },
        { title: '分公司', key: 'Company.CompanyName' },
        { title: '動作', key: 'Action', sortable: false, align: 'center'  },
    ]);
    const userEditDialog = ref<UserEditDialogConfig>({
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
        const url = '/api/Main/UserInfo';
        const param: UserInfoQueryViewModel = {
            Id:0,
            UserName: userName.value
        };

        loading.value = true;

        try {
            const response: ApiResponse<UserInfo[]> = await get<UserInfo[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                userData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const deleteData = async (userInfoId: number[]) => {
        const url = '/api/Main/UserInfo';       
        const data: DeleteViewModel = {
            Id: userInfoId,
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

    const addUser = () => {
        console.log('addUser')
        console.log(defaultData.value)


        actionMode.value = '新增';
        userEditDialog.value.add = JSON.parse(JSON.stringify(defaultData.value));  //Object.assign({}, defaultData.value);
        userEditDialog.value.visible = true;
    };

    const editUser = (user: UserInfo) => {
        actionMode.value = '更新';
        userEditDialog.value.edit = JSON.parse(JSON.stringify(user)); //user;
        userEditDialog.value.visible = true;
    };

    const deleteUser = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiUser = (selected: UserInfo[]) => {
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

    const userDialogResult = async (isSuccess: boolean) => {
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
