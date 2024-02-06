<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-row>
                <v-col cols="3">
                    <div class="font-weight-bold">申請日期(起)</div>
                    <v-text-field v-model="searchParam.DateS"
                                  type="date"
                                  density="compact"
                                  variant="outlined"
                                  clearable>
                    </v-text-field>
                </v-col>
                <v-col cols="3">
                    <div class="font-weight-bold">申請日期(迄)</div>
                    <v-text-field v-model="searchParam.DateE"
                                  type="date"
                                  density="compact"
                                  variant="outlined"
                                  clearable>
                    </v-text-field>
                </v-col>
                <v-col cols="3">
                    <div class="font-weight-bold">員工</div>
                    <v-select v-model="searchParam.User"
                              :items="userItems"
                              item-title="text"
                              item-value="value"
                              density="compact"
                              variant="outlined">
                    </v-select>
                </v-col>
                <div class="d-flex flex-wrap gap-2 mt-5">
                    <v-checkbox class="font-weight-bold"
                                v-model="searchParam.ApprovalStatus"
                                color="secondary"
                                label="未簽核"></v-checkbox>

                    <v-checkbox class="font-weight-bold"
                                v-model="searchParam.PaymentStatus"
                                color="secondary"
                                label="未撥發"></v-checkbox>
                </div>
            </v-row>
            <div class="d-flex flex-wrap gap-2 mt-5">
                <v-btn prepend-icon="mdi-magnify" color="primary" @click="searchAction" :loading="loading">
                    查詢
                </v-btn>
                <v-btn prepend-icon="mdi-export-variant" color="secondary" @click="">
                    匯出
                </v-btn>
            </div>

            <v-row justify="end">
                <v-col cols="auto" v-if="selected.length > 0">
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiFeeApplyApproval(selected)">
                        刪除
                    </v-btn>
                </v-col>
            </v-row>

            <!--tab-->
            <v-tabs v-model="tab" color="secondary" align-tabs="start" stacked class="mt-8">
                <v-tab :value="1">費用申請審核</v-tab>
                <v-tab :value="2">統計表</v-tab>
            </v-tabs>
            <v-window v-model="tab">
                <v-window-item :value="1">
                    <v-container fluid>
                        <ApprovalCard :search="feeApplyTableDialog.search"  @select="selectedResult" @delete="deleteResult" />
                    </v-container>
                </v-window-item>
                <v-window-item :value="2">
                    <v-container fluid>
                        <StatisticsCard />
                    </v-container>
                </v-window-item>
            </v-window>
        </v-card-item>
    </BaseCard>

    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type MessageDialogConfig, type DeleteDialogConfig, type SearchApprovalConfig } from '@/types/vueInterface';
    import { type FeeApplyApproval, type DeleteViewModel, type FeeApplyApprovalQueryViewModel, type UserInfo } from '@/types/apiInterface';

    import BaseCard from "@/components/BaseCard.vue";
    import SearchCard from '@/components/SearchCard.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import MessageDialog from '@/components/MessageDialog.vue';
    import ApprovalCard from '@/views/main/fee/feeApplyApproval/feeTabsComponents/ApprovalCard.vue';
    import StatisticsCard from '@/views/main/fee/feeApplyApproval/feeTabsComponents/StatisticsCard.vue';

    interface SelectedOption {
        text: string;
        value: number | null;
    }


    const tab = ref(null);
    const actionMode = ref('');
    const selected = ref<number[]>([]);
    const userItems = ref<SelectedOption[]>([]);
    const feeApplyApprovalData = ref<FeeApplyApproval[] | null>([]);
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
    const searchParam = ref<FeeApplyApprovalQueryViewModel>({
        DateS: null,
        DateE: null,
        ApprovalStatus: null,
        PaymentStatus: null,
        User: 0,
    });
    const feeApplyTableDialog = ref<SearchApprovalConfig>({
        search: null
    });

    onMounted(async () => {
        await getUser();
    });


    const getUser = async () => {
        const url = '/api/Main/UserInfo/GetByUser';
        const param = { Id: searchParam.value.User };

        try {
            const response: ApiResponse<UserInfo[]> = await get<UserInfo[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.EnglishName,
                        value: item.Id,
                    }));
                    userItems.value = [{ text: '全部', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const searchAction = () => {
        if (searchParam.value) {
            feeApplyTableDialog.value.search = searchParam.value;
        }
    };

    const searchItem = async () => {
        const url = '/api/Main/FeeApplyApproval';

        try {
            const response: ApiResponse<FeeApplyApproval[]> = await get<FeeApplyApproval[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                feeApplyApprovalData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/FeeApplyApproval';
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

    const deleteMultiFeeApplyApproval = (selected: FeeApplyApproval[]) => {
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

    const deleteResult = async (Id: number) => {
        // From ApprovalCard
        if (Id) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = [Id];
            deleteDialog.value.visible = true;
        }
    };

    const searchResult = async (condition: any) => {
        if (condition) {
            searchCard.value = condition;
        }
    };

    const feeApplyApprovalDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            openSuccessDialog(`${actionMode.value}成功！`);
            await searchItem();
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const selectedResult = async (select: any) => {
        selected.value = select;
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
