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
                                </v-row>
                            </v-card-item>
                        </div>
                    </v-expand-transition>
                </v-card-item>
            </v-card>

            <v-row justify="end">
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn v-permission="[22]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                        匯出
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-if="selected.length == 0">
                    <v-btn v-permission="[19]" prepend-icon="mdi-plus" color="secondary" @click="addFieldWork">
                        新增
                    </v-btn>
                </v-col>
                <v-col cols="auto" v-else>
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[21]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiFieldWork(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>
            <div>
                <v-tabs v-model="tab" color="secondary" align-tabs="start" stacked class="mt-8">
                    <v-tab :value="1">外勤申請</v-tab>
                    <v-tab :value="2" v-permission="[68]">外勤管理(管理者)</v-tab>
                    <v-tab :value="3" v-permission="[69]">統計表</v-tab>
                </v-tabs>
                <v-window v-model="tab">
                    <v-window-item :value="1">
                        <v-container fluid>
                            <!--<FieldWorkCard :data="fieldData" />-->
                            <FieldWorkCard :data="fieldData" @delete="deleteResult" @select="selectedMasterResult" @result="commonResult" />
                        </v-container>
                    </v-window-item>
                    <v-window-item :value="2">
                        <v-container fluid>
                            <FieldWorkMasterCard :data="fieldViewModelData" @select="selectedResult" @delete="deleteResult" @result="fieldDialogResult" @switchToTab="handleSwitchToTab" />
                        </v-container>
                    </v-window-item>
                    <v-window-item :value="3">
                        <v-container fluid>
                            <StatisticsCard />
                        </v-container>
                    </v-window-item>
                </v-window>
            </div>
        </v-card-item>


        <FieldWorkEditDialog v-model="fieldEditDialog.visible" @result="fieldDialogResult" :add="fieldEditDialog.add" :edit="fieldEditDialog.edit" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { useStore } from 'vuex';
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type FieldWorkEditDialogConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { type FieldWork, type FieldWorkQueryViewModel, type FieldWorkViewModel, type FieldWorkStatisticsViewModel, type FieldLocation, type DeleteViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';

    import BaseCard from "@/components/BaseCard.vue";
    import SearchCard from '@/components/SearchCard.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import FieldWorkMasterCard from '@/views/main/field/fieldTabsComponents/FieldWorkMasterCard.vue';
    import FieldWorkCard from '@/views/main/field/fieldTabsComponents/FieldWorkCard.vue';
    import StatisticsCard from '@/views/main/field/fieldTabsComponents/StatisticsCard.vue';
    import FieldWorkEditDialog from '@/components/main/field/FieldWorkEditDialog.vue';



    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const store = useStore();

    const tab = ref(null);
    const show = ref(false);
    const actionMode = ref('');
    const keywords = ref('');
    const selected = ref([]);

    const unitItems = ref<SelectedOption[]>([]);
    const fieldData = ref<FieldWork[] | null>([]);
    const fieldViewModelData = ref<FieldWorkStatisticsViewModel[] | null>([]);
    const defaultData = ref<FieldWorkViewModel>({
        Id: 0,
        FieldWorkDate: '',
        TimeS: '',
        TimeE: '',
        Memo: '',
        FieldLocationId: 0,
    });
    const searchCard = ref({
        sDateS: '',
        sDateE: '',
        sUser: 0,
        sTimePeriord: '',
    });
    const fieldEditDialog = ref<FieldWorkEditDialogConfig>({
        visible: false,
        add: null,
        edit: null,
    });
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });


    onMounted(async () => {
        await searchManagerItem();
        await searchItem();
        await getFieldLocation();              
    });

    const getFieldLocation = async () => {
        const url = '/api/Main/FieldLocation';

        try {
            const response: ApiResponse<FieldLocation[]> = await get<FieldLocation[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.Location,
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

    const searchManagerItem = async () => {
        const url = '/api/Main/FieldWork/GetMaster';
        const param: FieldWorkQueryViewModel = {
            DateS: searchCard.value.sDateS,
            DateE: searchCard.value.sDateE,
            UserInfoId: searchCard.value.sUser,
            TimePeriod: searchCard.value.sTimePeriord,
            KeyWords: keywords.value
        };

        try {
            const response: ApiResponse<FieldWorkStatisticsViewModel[]> = await get<FieldWorkStatisticsViewModel[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                fieldViewModelData.value = data || [];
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

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const deleteResult =  (Id: number) => {
        // From FieldWorkCard
        if (Id) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = [Id];
            deleteDialog.value.visible = true;
        }
    };

    const selectedMasterResult = async (select: any) => {
        selected.value = select;
    };

    const commonResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const searchResult =  (condition: any) => {
        if (condition) {
            searchCard.value = condition;
        }
    };

    const fieldDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchManagerItem();
            await searchItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const selectedResult = async (select: any) => {
        selected.value = select;
    };

    const handleSwitchToTab = async (Id: number) => {
        searchCard.value.sUser = Id;
        await searchItem();
        tab.value = 1 as any;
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
