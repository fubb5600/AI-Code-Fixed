<template>
    <BaseCard heading="員工帳號管理">
        <v-row class="align-center">
            <v-col cols="2">
                <v-btn class="mb-8" color="secondary"  density="compact" icon="mdi-plus" size="x-large" @click="addUser"></v-btn>
            </v-col>
            <v-col cols="8">
                <v-text-field v-model="userName"
                              density="compact"
                              variant="underlined"
                              :loading="loading"
                              label="名字查詢">
                </v-text-field>
            </v-col>
            <v-col cols="2">
                <v-btn class="mb-8" prepend-icon="mdi-magnify" color="primary"  @click="searchItem">
                    <template v-slot:prepend>
                        <v-icon color="#fffff"></v-icon>
                    </template>
                    SEARCH
                </v-btn>
            </v-col>
        </v-row>

        <v-card>
            <v-table>
                <thead>
                    <tr class="text-center">
                        <th>姓名</th>
                        <th>帳號(EMAIL)</th>
                        <th>密碼</th>
                        <th>權限</th>
                        <th>到職日</th>
                        <th>狀態</th>
                        <th>動作</th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="user in userData" :key="user.Account">
                        <td>
                            <h6 class="text-subtitle-1">{{user.UserName}}</h6>
                        </td>
                        <td>
                            <h6 class="text-subtitle-1">{{user.Account}}</h6>
                        </td>
                        <td>
                            <h6 class="text-subtitle-1">{{user.Password}}</h6>
                        </td>
                        <td>
                            <h6 class="text-subtitle-1">{{user.Permissions}}</h6>
                        </td>
                        <td>
                            <h6 class="text-subtitle-1">{{formatDateToString(user.OnBoardDate,{ pattern: 'YYYY-MM-DD' })}}</h6>
                        </td>
                        <td>
                            <h6 class="text-subtitle-1">{{displayNameForTableType(user.Status.toString()) }}</h6>
                        </td>
                        <td class="justify-center">
                            <v-tooltip location="top">
                                <template v-slot:activator="{ props }">
                                    <v-icon v-bind="props" @click="editUser(user)">
                                        mdi-lead-pencil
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
        <UserInfoEditDialog v-model="userEditDialog.visible" @result="userDialogResult" :userInfo="userEditDialog.user" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type UserEditDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { type UserInfo } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForTableType } from '@/utils/conversionUtils';
    import axios from 'axios';
    import BaseCard from "@/components/BaseCard.vue";
    import UserInfoEditDialog from '@/components/main/system/UserInfoEditDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue'
    import MessageDialog from '@/components/MessageDialog.vue';


    const loading = ref(false);
    const userName = ref('');
    const userData = ref<UserInfo[] | null>([]);
    const defaultUserData = ref<UserInfo>({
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
        EditDate: ''
    });
    const userEditDialog = ref<UserEditDialogConfig>({
        visible: false,
        user: null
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
    const actionMode = ref('');

    onMounted(async () => {
        await searchItem();
    });

    const searchItem = async () => {
        const url = '/api/Main/system/UserInfo/GetByUser';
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
        const url = '/api/Main/system/UserInfo';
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
        userEditDialog.value.user = defaultUserData.value;
        userEditDialog.value.visible = true;
    };

    const editUser = (user: UserInfo) => {
        actionMode.value = '更新';
        userEditDialog.value.user = user;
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

