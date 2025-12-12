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
                    <div class="font-weight-bold">請款類別</div>
                    <v-select v-model="PaymentTypeId"
                              :items="paymentItems"
                              item-title="text"
                              item-value="value"
                              density="compact"
                              variant="outlined"></v-select>
                </v-col>
            </v-row>
            <div class="d-flex align-center gap-2 mt-5">
                <v-btn prepend-icon="mdi-magnify" color="primary" @click="searchItem" :loading="loading">
                    查詢
                </v-btn>
                <v-btn v-permission="[28]" prepend-icon="mdi-plus" color="secondary" @click="addFeeApply">
                    新增費用項目
                </v-btn>
                <v-btn v-permission="[31]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                    匯出
                </v-btn>


                <v-spacer></v-spacer>
                <div v-if="selected.length > 0">
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn v-permission="[30]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiFeeApply(selected)">
                        刪除
                    </v-btn>
                </div>
            </div>

            <div>
                <v-tabs v-model="tab" color="secondary" align-tabs="start" stacked class="mt-8">
                    <v-tab :value="1">費用申請</v-tab>
                    <v-tab :value="2" v-permission="[34]">統計表</v-tab>
                </v-tabs>
                <v-window v-model="tab">
                    <v-window-item :value="1">
                        <v-container fluid>
                            <FeeApplyCard v-if="feeApplyApprovalData && feeApplyApprovalData.length > 0"
                                          :data="feeApplyApprovalData"
                                          @delete="deleteResult"
                                          @select="selectedMasterResult"
                                          @result="commonResult" />
                        </v-container>
                    </v-window-item>
                    <v-window-item :value="2">
                        <v-container fluid>
                            <StatisticsCard />
                        </v-container>
                    </v-window-item>
                </v-window>
            </div>
        </v-card-item>


        <FeeApplyAddDialog v-model="feeApplyAddDialog.visible" @result="feeApplyAddDialogResult" :add="feeApplyAddDialog.add"  @update:modelValue="onDialogVisibilityChange" />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted, computed } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type FeeApplyAddDialogConfig, type MessageDialogConfig, type DeleteDialogConfig } from '@/types/vueInterface';
    import { type FeeApply, type FeeApplyViewModel, type FeeApplyApproval, type DeleteViewModel, type PaymentType, type FeeApplyQueryViewModel } from '@/types/apiInterface';
    import { useStore } from 'vuex';

    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import FeeApplyCard from '@/views/main/fee/feeTabsComponents/FeeApplyCard.vue';
    import StatisticsCard from '@/views/main/field/fieldTabsComponents/StatisticsCard.vue';
    import FeeApplyAddDialog from '@/components/main/fee/FeeApplyAddDialog.vue';

    const store = useStore();

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const selected = ref([]);
    const actionMode = ref('');
    const isMaster = ref(false);
    const tab = ref(null);
    const DateS = ref('');
    const DateE = ref('');
    const PaymentTypeId = ref(0);
    const loading = ref(false);
    const paymentItems = ref<SelectedOption[]>([]);
    const feeApplyData = ref<FeeApply[] | null>([]);
    const feeApplyApprovalData2 = ref<FeeApplyApproval[] | null>([]);
    const feeApplyApprovalData = ref<FeeApplyApproval[] | null>([]);
    const defaultData = ref<FeeApplyViewModel>({
        Id: 0,
        ProductName: '',
        Type: '',
        Unit: '',
        Count: 0,
        Price: 0,
        ReceiptNumber: '',
        InvoiceNumber: '',
        InvoiceDate: '',
        Memo: '',
        UserInfoId: 0,
        PaymentTypeId: 0,
        FeeApplyApprovalId: 0
    });
    const feeApplyAddDialog = ref<FeeApplyAddDialogConfig>({
        visible: false,
        add: null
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


    const role = computed(() => {
        return Number(store.state.Role);
    });

    onMounted(async () => {
        await searchApprovalItem();
        await getPaymentType();
    });

    const searchItem = async () => {
        if (!DateS.value && !DateE.value && (!PaymentTypeId.value || PaymentTypeId.value === 0)) {
            openErrorDialog('請先選擇查詢條件');
            return;
        }
        const url = '/api/Main/FeeApply';
        const param: FeeApplyQueryViewModel = {
            DateS: DateS.value,
            DateE: DateE.value,
            PaymentTypeId: PaymentTypeId.value
        }

        try {
            loading.value = true;
            const response: ApiResponse<FeeApply[]> = await get<FeeApply[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                feeApplyData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        } finally {
            loading.value = false;
        }
    };

    const searchApprovalItem = async () => {
        const url = '/api/Main/FeeApplyApproval';

        try {
            const response: ApiResponse<FeeApplyApproval[]> = await get<FeeApplyApproval[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                feeApplyApprovalData.value = data || [];
                feeApplyApprovalData2.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }
    };

    const getPaymentType = async () => {
        const url = '/api/Main/FeeApply/GetPaymentType';

        try {
            const response: ApiResponse<PaymentType[]> = await get<PaymentType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TypeName,
                        value: item.Id,
                    }));
                    paymentItems.value = [{ text: '請選擇', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const deleteData = async (Id: number[]) => {
        let url = ''
        if (isMaster.value) {
            url = '/api/Main/FeeApplyApproval';
        }
        else {
            url = '/api/Main/FeeApply';
        }

        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
                await searchApprovalItem();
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

    const addFeeApply = () => {
        actionMode.value = '新增';
        feeApplyAddDialog.value.add = JSON.parse(JSON.stringify(defaultData.value));  //Object.assign({}, defaultData.value);
        feeApplyAddDialog.value.visible = true;
    };      

    const onDialogVisibilityChange = async (isVisible: boolean) => {
        if (!isVisible) {
            await searchApprovalItem(); // 彈跳視窗關閉後執行
        }
    };

    const deleteFeeApply = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiFeeApply = (selected: FeeApply[]) => {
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
        // From FeeApplyCard
        if (Id) {
            actionMode.value = '刪除';
            isMaster.value = true;
            deleteDialog.value.Id = [Id];
            deleteDialog.value.visible = true;
        }
    };

    const feeApplyDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            await searchApprovalItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const feeApplyAddDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchApprovalItem();
            openSuccessDialog('新增成功！');
        } else {
            openErrorDialog('新增失敗！');
        }
    };

    const commonResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            await searchApprovalItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
    };

    const selectedResult = async (select: any) => {
        selected.value = select;
        isMaster.value = false;
    };

    const selectedMasterResult = async (select: any) => {
        selected.value = select;
        isMaster.value = true;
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
