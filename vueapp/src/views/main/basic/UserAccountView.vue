<template>
    <BaseCard>
        <v-card-item class="pa-10">
            <UserForm :data="userData"   @result="userFormResult"  :isShowSave="isShowSave"/>
        </v-card-item>

        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>



<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type UserInfo } from '@/types/apiInterface';
    import { type MessageDialogConfig } from '@/types/vueInterface';
    import { useStore } from 'vuex';

    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import UserForm from "@/components/UserForm.vue";

    const store = useStore();
    const userData = ref<UserInfo | null>();
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });

    const isShowSave = ref<boolean>(true);  //控制按鈕是否顯示  

    onMounted(async () => {
        await searchItem();

        //儲存按鈕是否顯示
        //if (userData.value !== null && userData.value.GroupId !== 3) {
        //    isShowSave.value = true;
        //}
    });

    const searchItem = async () => {
        const url = '/api/Main/UserInfo/GetByUser';

        try {
            const response: ApiResponse<UserInfo> = await get<UserInfo>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                userData.value = data;                               
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };    

    const userFormResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog('更新成功！');
            await searchItem();
        }
        else {
            openErrorDialog('更新失敗！');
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
