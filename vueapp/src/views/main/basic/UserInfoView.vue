<template>
    <BaseCard heading="員工帳號管理">
        <v-container>
            <v-row justify="end">
                <v-col cols="4">
                    <v-text-field v-model="userName"
                                  label="名字查詢"
                                  variant="outlined"
                                  density="compact"
                                  single-line
                                  hide-details>
                        <template v-slot:prepend-inner>
                            <v-tooltip location="bottom">
                                <template v-slot:activator="{ props }">
                                    <v-icon v-bind="props"
                                            icon="mdi-magnify" @click="searchItem" :loading="loading"></v-icon>
                                </template>

                                SEARCH
                            </v-tooltip>
                            <v-divider class="ms-3" inset vertical></v-divider>
                        </template>
                    </v-text-field>
                </v-col>
                <v-col cols="auto">
                    <v-btn class="mb-10 mt-1" prepend-icon="mdi-plus" color="secondary" @click="addUser">
                        ADDNEW
                    </v-btn>
                </v-col>
            </v-row>

            <v-card>
                <v-table class="sample-table">
                    <thead>
                        <tr>
                            <th>姓名</th>
                            <th>帳號(EMAIL)</th>
                            <th>職稱</th>
                            <th>權限</th>
                            <th>群組</th>
                            <th>狀態</th>
                            <th>動作</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="(user,index) in userData" :key="user.Id" v-bind:class="{'table-subColor':index % 2 == 1}">
                            <td>
                                <h6 class="text-subtitle-1">{{user.EnglishName}}</h6>
                            </td>
                            <td>
                                <h6 class="text-subtitle-1">{{user.Account}}</h6>
                            </td>
                            <td>
                                <h6 class="text-subtitle-1">{{user.Title}}</h6>
                            </td>
                            <td>
                                <h6 class="text-subtitle-1">{{user.Permissions}}</h6>
                            </td>
                            <td>
                                <h6 class="text-subtitle-1">{{user.Group}}</h6>
                            </td>
                            <td :style="{ color: user.Status.toString() === 'true' ? 'green' : user.Status.toString() === 'false' ? 'red' : '' }">
                                <h6 class="text-subtitle-1">
                                    <v-icon size="small">
                                        {{ user.Status.toString() === 'true' ? 'mdi-check-circle-outline' : user.Status.toString() === 'false' ? 'mdi-minus-circle-outline' : '' }}
                                    </v-icon>
                                    {{displayNameForTableType(user.Status.toString()) }}
                                </h6>
                            </td>
                            <td class="justify-center">
                                <v-tooltip location="top">
                                    <template v-slot:activator="{ props }">
                                        <v-icon v-bind="props" @click="editUser(user)">
                                            mdi-account-edit
                                        </v-icon>
                                    </template>
                                    <span>編輯</span>
                                </v-tooltip>
                                <v-tooltip location="top">
                                    <template v-slot:activator="{ props }">
                                        <v-icon v-bind="props" @click="deleteUser(user.Id)">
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
            <UserInfoEditDialog v-model="userEditDialog.visible" @result="userDialogResult" :add="userEditDialog.add" :edit="userEditDialog.edit" />
            <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
        </v-container>
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type UserEditDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { type UserInfo, type UserInfoViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForTableType } from '@/utils/conversionUtils';
    import BaseCard from "@/components/BaseCard.vue";
    import UserInfoEditDialog from '@/components/main/basic/UserInfoEditDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue'
    import MessageDialog from '@/components/MessageDialog.vue';


    const actionMode = ref('');
    const loading = ref(false);
    const userName = ref('');
    const userData = ref<UserInfo[] | null>([]);
    const defaultData = ref<UserInfoViewModel>({
        Id: 0,
        UserName: '',
        EnglishName: '',
        IDNo: '',
        Tel: '',
        Account: '',
        Password: '',
        Permissions: '',
        OnBoardDate: '',
        Status: true,
        Title: '',
        Group: '',
        Seniority: '',
    });
    const userEditDialog = ref<UserEditDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: 0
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
        const url = '/api/Main/UserInfo/GetByUser';
        const param = { UserName: userName.value };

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

    const deleteData = async (userInfoId: number) => {
        const url = '/api/Main/UserInfo';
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

    const addUser = () => {
        actionMode.value = '新增';
        userEditDialog.value.add = Object.assign({}, defaultData.value);
        userEditDialog.value.visible = true;
    };

    const editUser = (user: UserInfo) => {
        actionMode.value = '更新';
        userEditDialog.value.edit = user;
        userEditDialog.value.visible = true;
    };

    const deleteUser = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = Id;
        deleteDialog.value.visible = true;
    };

    const deleteDialogResult = async (userInfoId: number) => {
        if (userInfoId) {
            deleteData(userInfoId);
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
