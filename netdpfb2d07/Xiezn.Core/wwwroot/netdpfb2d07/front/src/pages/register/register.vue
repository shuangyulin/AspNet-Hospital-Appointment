<template>
	<div>

		<div class="container">
			<el-form class='rgs-form animate__animated animate__fadeInLeft' v-if="pageFlag=='register'" ref="registerForm" :model="registerForm" :rules="rules">
				<div class="rgs-form2">
					<div class="title">医院预约系统注册</p></div>
					<el-form-item class="list-item" v-if="tableName=='huanzhe'" prop="huanzhezhanghao">
						<div class="label" :class="changeRules('huanzhezhanghao')?'required':''">患者账号：</div>
						<el-input v-model="registerForm.huanzhezhanghao"  placeholder="请输入患者账号" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='huanzhe'" prop="mima">
						<div class="label" :class="changeRules('mima')?'required':''">密码：</div>
						<el-input v-model="registerForm.mima" type="password" placeholder="请输入密码" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='huanzhe'" prop="mima2">
						<div class="label" :class="changeRules('mima')?'required':''">确认密码：</div>
						<el-input v-model="registerForm.mima2" type="password" placeholder="请再次输入密码" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='huanzhe'" prop="touxiang">
						<div class="label" :class="changeRules('touxiang')?'required':''">头像：</div>
						<file-upload
							tip="点击上传头像"
							action="file/upload"
							:limit="1"
							:multiple="true"
							:fileUrls="registerForm.touxiang?registerForm.touxiang:''"
							@change="huanzhetouxiangUploadChange"
						></file-upload>
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='huanzhe'" prop="huanzhexingming">
						<div class="label" :class="changeRules('huanzhexingming')?'required':''">患者姓名：</div>
						<el-input v-model="registerForm.huanzhexingming"  placeholder="请输入患者姓名" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='huanzhe'" prop="xingbie">
						<div class="label" :class="changeRules('xingbie')?'required':''">性别：</div>
						<el-select v-model="registerForm.xingbie" placeholder="请选择性别" >
							<el-option
								v-for="(item,index) in huanzhexingbieOptions"
								:key="index"
								:label="item"
								:value="item">
							</el-option>
						</el-select>
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='huanzhe'" prop="huanzhedianhua">
						<div class="label" :class="changeRules('huanzhedianhua')?'required':''">患者电话：</div>
						<el-input v-model="registerForm.huanzhedianhua"  placeholder="请输入患者电话" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='huanzhe'" prop="nianling">
						<div class="label" :class="changeRules('nianling')?'required':''">年龄：</div>
						<el-input v-model.number="registerForm.nianling"  placeholder="请输入年龄" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='yisheng'" prop="yishengzhanghao">
						<div class="label" :class="changeRules('yishengzhanghao')?'required':''">医生账号：</div>
						<el-input v-model="registerForm.yishengzhanghao"  placeholder="请输入医生账号" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='yisheng'" prop="mima">
						<div class="label" :class="changeRules('mima')?'required':''">密码：</div>
						<el-input v-model="registerForm.mima" type="password" placeholder="请输入密码" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='yisheng'" prop="mima2">
						<div class="label" :class="changeRules('mima')?'required':''">确认密码：</div>
						<el-input v-model="registerForm.mima2" type="password" placeholder="请再次输入密码" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='yisheng'" prop="xingbie">
						<div class="label" :class="changeRules('xingbie')?'required':''">性别：</div>
						<el-select v-model="registerForm.xingbie" placeholder="请选择性别" >
							<el-option
								v-for="(item,index) in yishengxingbieOptions"
								:key="index"
								:label="item"
								:value="item">
							</el-option>
						</el-select>
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='yisheng'" prop="yishengxingming">
						<div class="label" :class="changeRules('yishengxingming')?'required':''">医生姓名：</div>
						<el-input v-model="registerForm.yishengxingming"  placeholder="请输入医生姓名" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='yisheng'" prop="lianxidianhua">
						<div class="label" :class="changeRules('lianxidianhua')?'required':''">联系电话：</div>
						<el-input v-model="registerForm.lianxidianhua"  placeholder="请输入联系电话" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='yisheng'" prop="touxiang">
						<div class="label" :class="changeRules('touxiang')?'required':''">头像：</div>
						<file-upload
							tip="点击上传头像"
							action="file/upload"
							:limit="1"
							:multiple="true"
							:fileUrls="registerForm.touxiang?registerForm.touxiang:''"
							@change="yishengtouxiangUploadChange"
						></file-upload>
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='yisheng'" prop="zhicheng">
						<div class="label" :class="changeRules('zhicheng')?'required':''">职称：</div>
						<el-input v-model="registerForm.zhicheng"  placeholder="请输入职称" />
					</el-form-item>
					<el-form-item class="list-item" v-if="tableName=='yisheng'" prop="keshimingcheng">
						<div class="label" :class="changeRules('keshimingcheng')?'required':''">科室名称：</div>
						<el-input v-model="registerForm.keshimingcheng"  placeholder="请输入科室名称" />
					</el-form-item>
					<div class="register-btn">
						<div class="register-btn1">
							<el-button class="register_btn" type="primary" @click="submitForm('registerForm')">注册</el-button>
						</div>
						<div class="register-btn2">
							<router-link class="has_btn" to="/login">已有账号，直接登录</router-link>
						</div>
					</div>
				</div>
				<div class="idea1"></div>
				<div class="idea2"></div>
			</el-form>
		</div>
	</div>
</div>
</template>

<script>
	import 'animate.css';

export default {
    //数据集合
    data() {
		return {
            pageFlag : '',
			tableName: '',
			registerForm: {},
			forgetForm: {},
			rules: {},
			requiredRules: {},
            huanzhexingbieOptions: [],
            yishengxingbieOptions: [],
		}
    },
	mounted() {
		if(this.$route.query.pageFlag=='register'){
			this.tableName = this.$route.query.role;
			if(this.tableName=='huanzhe'){
				this.registerForm = {
					huanzhezhanghao: '',
					mima: '',
					mima2: '',
					touxiang: '',
					huanzhexingming: '',
					xingbie: '',
					huanzhedianhua: '',
					nianling: '',
					jiuzhenkahao: this.getUUID(),
					sfsh: '',
					shhf: '',
				}
			}
			if(this.tableName=='yisheng'){
				this.registerForm = {
					yishengzhanghao: '',
					mima: '',
					mima2: '',
					xingbie: '',
					yishengxingming: '',
					lianxidianhua: '',
					touxiang: '',
					zhicheng: '',
					keshimingcheng: '',
					sfsh: '',
					shhf: '',
				}
			}
			if ('huanzhe' == this.tableName) {
				this.rules.huanzhezhanghao = [{ required: true, message: '请输入患者账号', trigger: 'blur' }];
				this.requiredRules.huanzhezhanghao = [{ required: true, message: '请输入患者账号', trigger: 'blur' }]
			}
			if ('huanzhe' == this.tableName) {
				this.rules.mima = [{ required: true, message: '请输入密码', trigger: 'blur' }];
				this.requiredRules.mima = [{ required: true, message: '请输入密码', trigger: 'blur' }]
			}
			if ('huanzhe' == this.tableName) {
				this.rules.huanzhexingming = [{ required: true, message: '请输入患者姓名', trigger: 'blur' }];
				this.requiredRules.huanzhexingming = [{ required: true, message: '请输入患者姓名', trigger: 'blur' }]
			}
			this.huanzhexingbieOptions = "男,女".split(',');
			if ('huanzhe' == this.tableName) {
				this.rules.huanzhedianhua = [{ required: true, validator: this.$validate.isMobile, trigger: 'blur' }];
			}
			if ('huanzhe' == this.tableName) {
				this.rules.nianling = [{ required: true, validator: this.$validate.isIntNumerNotNull, trigger: 'blur' }];
				this.requiredRules.nianling = [{ required: true, message: '请输入年龄', trigger: 'blur' }]
			}
			if ('yisheng' == this.tableName) {
				this.rules.yishengzhanghao = [{ required: true, message: '请输入医生账号', trigger: 'blur' }];
				this.requiredRules.yishengzhanghao = [{ required: true, message: '请输入医生账号', trigger: 'blur' }]
			}
			if ('yisheng' == this.tableName) {
				this.rules.mima = [{ required: true, message: '请输入密码', trigger: 'blur' }];
				this.requiredRules.mima = [{ required: true, message: '请输入密码', trigger: 'blur' }]
			}
			this.yishengxingbieOptions = "男,女".split(',');
			if ('yisheng' == this.tableName) {
				this.rules.yishengxingming = [{ required: true, message: '请输入医生姓名', trigger: 'blur' }];
				this.requiredRules.yishengxingming = [{ required: true, message: '请输入医生姓名', trigger: 'blur' }]
			}
			if ('yisheng' == this.tableName) {
				this.rules.lianxidianhua = [{ required: true, validator: this.$validate.isMobile, trigger: 'blur' }];
			}
			if ('yisheng' == this.tableName) {
				this.rules.keshimingcheng = [{ required: true, message: '请输入科室名称', trigger: 'blur' }];
				this.requiredRules.keshimingcheng = [{ required: true, message: '请输入科室名称', trigger: 'blur' }]
			}
		}
	},
    created() {
		this.pageFlag = this.$route.query.pageFlag;
    },
    //方法集合
    methods: {
		changeRules(name){
			if(this.requiredRules[name]){
				return true
			}
			return false
		},
		// 获取uuid
		getUUID () {
			return new Date().getTime();
		},
        // 下二随
		huanzhetouxiangUploadChange(fileUrls) {
			this.registerForm.touxiang = fileUrls.replace(new RegExp(this.$config.baseUrl,"g"),"");
		},
		yishengtouxiangUploadChange(fileUrls) {
			this.registerForm.touxiang = fileUrls.replace(new RegExp(this.$config.baseUrl,"g"),"");
		},

		// 多级联动参数


		submitForm(formName) {
			this.$refs[formName].validate((valid) => {
				if (valid) {
					var url=this.tableName+"/register";
					if(this.tableName=='huanzhe'){
						this.registerForm.sfsh = '待审核'
					}
					if(`huanzhe` == this.tableName && this.registerForm.mima!=this.registerForm.mima2) {
						this.$message.error(`两次密码输入不一致`);
						return
					}
					if(this.tableName=='huanzhe' && this.registerForm.jiuzhenkahao){
						this.registerForm.jiuzhenkahao = String(this.registerForm.jiuzhenkahao)
					}
					if(this.tableName=='yisheng'){
						this.registerForm.sfsh = '待审核'
					}
					if(`yisheng` == this.tableName && this.registerForm.mima!=this.registerForm.mima2) {
						this.$message.error(`两次密码输入不一致`);
						return
					}
					this.$http.post(url, this.registerForm).then(res => {
						if (res.data.code === 0) {
							this.$message({
								message: '注册成功',
								type: 'success',
								duration: 1500,
								onClose: () => {
									this.$router.push('/login');
								}
							});
						} else {
							this.$message.error(res.data.msg);
						}
					});
				} else {
					return false;
				}
			});
		},
		resetForm(formName) {
			this.$refs[formName].resetFields();
		}
    }
}
</script>

<style rel="stylesheet/scss" lang="scss" scoped>
	.container {
		background: url(http://codegen.caihongy.cn/20250218/13ecf8e0460f4d09aef16e95d810561b.png) center / 100% 100%;
		display: flex;
		width: 100%;
		min-height: 100vh;
		justify-content: flex-start;
		align-items: flex-start;
		height: auto;
		position: relative;
		background: url(http://codegen.caihongy.cn/20250218/13ecf8e0460f4d09aef16e95d810561b.png) center / 100% 100%;
		.rgs-form {
			padding: 0;
			margin: 0 0 0 50px;
			display: flex;
			border-color: rgb(134, 190, 125);
			border-radius: 0 0 60px 60px;
			box-shadow: 0px 4px 4px 0px rgba(0, 0, 0, 0.25);
			overflow: auto;
			background: #fff;
			width: 660px;
			border-width: 0;
			align-items: center;
			border-style: solid;
			height: 80vh;
			.rgs-form2 {
				padding: 30px 0;
				margin: 0 auto;
				width: 400px;
				height: 100%;
				.title {
					margin: 0 0 30px 0;
					text-shadow: none;
					color: #1964E3;
					font-weight: 700;
					width: 100%;
					font-size: 22px;
					line-height: 33px;
					text-align: center;
				}
				.subtitle {
					margin: 0 0 10px 0;
					text-shadow: 4px 4px 2px rgba(64, 158, 255, .5);
					color: rgba(64, 158, 255, 1);
					width: 100%;
					font-size: 20px;
					line-height: 44px;
					text-align: center;
				}
				.list-item {
					border: none;
					border-radius: 5px;
					padding: 0;
					box-shadow: 0px 4px 4px 0px rgba(0, 0, 0, 0.25);
					margin: 0 0 30px 0;
					background: #fff;
					display: flex;
					width: 100%;
					align-items: center;
					/deep/.el-form-item__content {
						display: flex;
						width: 100%;
						.label {
							border-radius: 2px;
							margin: 8px 0 0;
							color: #FE7715;
							flex: none;
							background: none;
							width: 120px;
							font-size: 14px;
							line-height: 28px;
							text-align: center;
							height: 28px;
						}
						
						.required {
							position: relative;
						}
						.required::after{
							color: red;
							left: 2px;
							position: absolute;
							content: "*";
						}
						.el-input {
							width: 100%;
						}
						.el-input .el-input__inner {
							border: none;
							padding: 0 10px;
							outline: none;
							color: #000;
							flex: auto;
							background: none;
							width: 100%;
							font-size: 14px;
							height: 44px;
						}
						.el-input .el-input__inner:focus {
							border: none;
							padding: 0 10px;
							outline: none;
							color: #000;
							flex: auto;
							background: none;
							width: 100%;
							font-size: 14px;
							height: 44px;
						}
						.el-input-number {
							width: 100%;
						}
						.el-input-number .el-input__inner {
							text-align: left;
							border: none;
							padding: 0 10px;
							outline: none;
							color: #000;
							flex: auto;
							background: none;
							width: 100%;
							font-size: 14px;
							height: 44px;
						}
						.el-input-number .el-input-number__decrease {
							display: none;
						}
						.el-input-number .el-input-number__increase {
							display: none;
						}
						.el-select {
							width: 100%;
						}
						.el-select .el-input__inner {
							border: none;
							padding: 0 10px;
							outline: none;
							color: #000;
							flex: auto;
							background: none;
							width: 100%;
							font-size: 14px;
							height: 44px;
						}
						.el-select .el-input__inner:focus {
							border: none;
							padding: 0 10px;
							outline: none;
							color: #000;
							flex: auto;
							background: none;
							width: 100%;
							font-size: 14px;
							height: 44px;
						}
						.el-date-editor {
							width: 100%;
						}
						.el-date-editor .el-input__inner {
							border: none;
							padding: 0 10px 0 40px;
							outline: none;
							color: #000;
							flex: auto;
							background: none;
							width: 100%;
							font-size: 14px;
							height: 44px;
						}
						.el-date-editor .el-input__inner:focus {
							border: none;
							padding: 0 10px 0 40px;
							outline: none;
							color: #000;
							flex: auto;
							background: none;
							width: 100%;
							font-size: 14px;
							height: 44px;
						}
						.el-upload--picture-card {
							background: transparent;
							border: 0;
							border-radius: 0;
							width: auto;
							height: auto;
							line-height: initial;
							vertical-align: middle;
						}
						.upload .upload-img {
							border: 1px dashed #000;
							cursor: pointer;
							border-radius: 8px;
							color: rgba(64, 158, 255, 1);
							width: 80px;
							font-size: 32px;
							line-height: 80px;
							text-align: center;
							height: 80px;
						}
						.el-upload-list .el-upload-list__item {
							border: 1px dashed #000;
							cursor: pointer;
							border-radius: 8px;
							color: rgba(64, 158, 255, 1);
							width: 80px;
							font-size: 32px;
							line-height: 80px;
							text-align: center;
							height: 80px;
							font-size: 14px;
							line-height: 1.8;
						}
						.el-upload .el-icon-plus {
							border: 1px dashed #000;
							cursor: pointer;
							border-radius: 8px;
							color: rgba(64, 158, 255, 1);
							width: 80px;
							font-size: 32px;
							line-height: 80px;
							text-align: center;
							height: 80px;
						}
						.el-upload__tip {
							color: #838fa1;
						}
						.emailInput {
							border: none;
							padding: 0 10px;
							outline: none;
							color: #000;
							flex: auto;
							background: none;
							width: 100%;
							font-size: 14px;
							height: 44px;
						}
						.emailInput:focus {
							border: none;
							padding: 0 10px;
							outline: none;
							color: #000;
							flex: auto;
							background: none;
							width: 100%;
							font-size: 14px;
							height: 44px;
						}
						.el-btn {
							border: 0;
							cursor: pointer;
							padding: 0;
							margin: 0;
							color: #fff;
							font-size: 12px;
							border-radius: 0 4px 4px 0;
							box-shadow: none;
							outline: none;
							background: #FE7715;
							flex: none;
							width: 100px;
							height: 44px;
						}
						.el-btn:hover {
							opacity: 0.7;
						}
						
						.el-input__inner::placeholder {
							color: #CDCDCD;
							font-size: 14px;
						}
						input::placeholder {
							color: #CDCDCD;
							font-size: 14px;
						}
						.editor {
							width: 100%;
							height: auto;
						}
					}
				}
				.register-btn {
					padding: 0 0 20px 0;
					width: 100%;
				}
				.register-btn1 {
					width: 100%;
				}
				.register-btn2 {
					margin: 6px 0 0;
					width: 100%;
				}
				.register_btn {
					border: none;
					cursor: pointer;
					padding: 0 30px;
					margin: 0;
					color: #fff;
					font-weight: 600;
					letter-spacing: 2px;
					font-size: 20px;
					border-radius: 4px;
					outline: none;
					background: #FE7715;
					width: 100%;
					height: 50px;
				}
				.register_btn:hover {
					opacity: 0.5;
				}
				.has_btn {
					cursor: pointer;
					padding: 0;
					color: #000;
					display: inline-block;
					text-decoration: none;
					font-size: 14px;
					line-height: 1;
				}
				.has_btn:hover {
					opacity: 0.5;
				}
			}
			.idea1 {
				background: red;
				display: none;
				width: 100%;
				height: 40px;
			}
			.idea2 {
				background: blue;
				display: none;
				width: 100%;
				height: 40px;
			}
		}
	}
	
	::-webkit-scrollbar {
		display: none;
	}
</style>
