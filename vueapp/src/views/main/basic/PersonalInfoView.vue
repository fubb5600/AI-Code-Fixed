<template>
    <BaseCard>
        <v-card-item class="pa-10" v-if="role == 3">
            <PersonalInfoForm :data="personalInfoData" @result="personalInfoFormResult" />
        </v-card-item>


        <v-card-item class="pt-5" v-else>
            <PersonalInfoCard :data="personalInfoData" @result="personalInfoCardResult" />
        </v-card-item>

        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>



<script setup lang="ts">
    import { ref, computed, onBeforeMount } from 'vue';
    import { get, type ApiResponse } from '@/services/api';
    import { type PersonalInfo, type PersonalInfoQueryViewModel } from '@/types/apiInterface';
    import { type MessageDialogConfig } from '@/types/vueInterface';
    import { useStore } from 'vuex';

    import BaseCard from '@/components/BaseCard.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import PersonalInfoForm from '@/components/main/basic/PersonalInfoForm.vue';
    import PersonalInfoCard from '@/views/main/basic/personalComponents/PersonalInfoCard.vue';


    const store = useStore();
    const actionMode = ref('');
    const personalInfoData = ref<PersonalInfo[] | null>();
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });

    const role = computed(() => {
        return Number(store.getters.getUserGroup);
    });

    onBeforeMount(() => {
        searchItem(Number(store.state.Role));
    });

    const searchItem = async (roleValue: number) => {
        const url = '/api/Main/PersonalInfo';
        const param: PersonalInfoQueryViewModel =
        {
            Role: roleValue,
            KeyWords: ''
        };

        try {
            const response: ApiResponse<any> = await get<any>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                personalInfoData.value = data.length > 0 ? data : [{
                    Id: 0,
                    Gender: '',
                    BloodType: '',
                    Birth: '',
                    MaritalStatus: '',
                    IDNo: '',
                    MobilePhone: '',
                    ResidenceAddr: '',
                    Address: '',
                    EmergencyContact: '',
                    Relationships: '',
                    HomePhone: '',
                    CellPhone: '',
                    CollegeGraduated: '',
                    Department: '',
                    Degree: '',
                    GraduationOrNot: '',
                    EnrollmentDate: '',
                    WithdrawalDate: '',
                    Memo: '',
                    FileName: '',
                    UploadDate: '',
                    Path: '',
                    EditDate: '',
                    UserInfoId: store.state.UserData.Id,  //設定登入者Id
                    WorkExperience: [],
                    FamilyBackground: [],
                    AchievementExperience: [],
                    SkillRecord: [],
                    Certificate: []
                }];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const personalInfoFormResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog('更新成功！');
            await searchItem(role.value);
        }
        else {
            openErrorDialog('更新失敗！');
        }
    };

    const personalInfoCardResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog(`${actionMode.value}成功！`);
            await searchItem(role.value);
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
