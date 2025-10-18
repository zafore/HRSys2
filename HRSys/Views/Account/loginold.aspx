@using Present.Models
@model LoginViewModel
@{
    ViewBag.Title = "Log in";
    Layout = null;
}
<link rel="icon" href="~/assets/img/brand/favicon.ico" type="image/x-icon" />
<link href="~/Content/Loader.css" rel="stylesheet" />
<!-- Title -->
<title>نظام حاضر</title>

<!-- Font Awesome -->
<link href="~/assets/plugins/fontawesome-free/css/all.min.css" rel="stylesheet">

<!-- Bootstrap -->
<link href="~/assets/plugins/bootstrap/css/bootstrap.min.css" rel="stylesheet">

<!-- Ionicons -->
<link href="~/assets/plugins/ionicons/css/ionicons.min.css" rel="stylesheet">

<!-- Typicons -->
<link href="~/assets/plugins/typicons.font/typicons.css" rel="stylesheet">

<!-- Sidebar css -->
<link href="~/assets/plugins/sidebar/sidebar.css" rel="stylesheet">

<!-- Side menu css-->
<link href="~/assets/plugins/sidemenu/sidemenu.css" rel="stylesheet">

<!-- Custom Scroll bar-->
<link href="~/assets/plugins/mscrollbar/jquery.mCustomScrollbar.css" rel="stylesheet" />

<!-- Style Css -->
<link href="~/assets/css/dashboard-three.css" rel="stylesheet">
<link href="~/assets/css/dashboard-three-dark.css" rel="stylesheet">

<!-- Icon Style -->
<link href="~/assets/css/icons.css" rel="stylesheet">
<script src="~/BLL/Loader.js"></script>
<style>
    body {
    margin: 0;
    color: #c8c8c8;
    background: #fff;
    font: 600 16px/18px 'Open Sans', sans-serif
}

.login-box {
    width: 100%;
    margin: auto;
    max-width: 525px;
    min-height: 670px;
    position: relative;
    background: url(https://images.unsplash.com/photo-1507208773393-40d9fc670acf?ixlib=rb-1.2.1&ixid=eyJhcHBfaWQiOjEyMDd9&auto=format&fit=crop&w=1268&q=80) no-repeat center;
    box-shadow: 0 12px 15px 0 rgba(0, 0, 0, .24), 0 17px 50px 0 rgba(0, 0, 0, .19)
}

.login-snip {
    width: 100%;
    height: 100%;
    position: absolute;
    padding: 90px 70px 50px 70px;
    background: rgba(0, 77, 77, .9)
}

.login-snip .login,
.login-snip .sign-up-form {
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    position: absolute;
    transform: rotateY(180deg);
    backface-visibility: hidden;
    transition: all .4s linear
}

.login-snip .sign-in,
.login-snip .sign-up,
.login-space .group .check {
    display: none
}

.login-snip .tab,
.login-space .group .label,
.login-space .group .button {
    text-transform: uppercase
}

.login-snip .tab {
    font-size: 22px;
    margin-right: 15px;
    padding-bottom: 5px;
    margin: 0 15px 10px 0;
    display: inline-block;
    border-bottom: 2px solid transparent
}

.login-snip .sign-in:checked+.tab,
.login-snip .sign-up:checked+.tab {
    color: #fff;
    border-color: #1161ee
}

.login-space {
    min-height: 345px;
    position: relative;
    perspective: 1000px;
    transform-style: preserve-3d
}

.login-space .group {
    margin-bottom: 15px
}

.login-space .group .label,
.login-space .group .input,
.login-space .group .button {
    width: 100%;
    color: #fff;
    display: block
}

.login-space .group .input,
.login-space .group .button {
    border: none;
    padding: 15px 20px;
    border-radius: 25px;
    background: rgba(255, 255, 255, .1)
}

.login-space .group input[data-type="password"] {
    text-security: circle;
    -webkit-text-security: circle
}

.login-space .group .label {
    color: #aaa;
    font-size: 12px
}

.login-space .group .button {
    background: #1161ee
}

.login-space .group label .icon {
    width: 15px;
    height: 15px;
    border-radius: 2px;
    position: relative;
    display: inline-block;
    background: rgba(255, 255, 255, .1)
}

.login-space .group label .icon:before,
.login-space .group label .icon:after {
    content: '';
    width: 10px;
    height: 2px;
    background: #fff;
    position: absolute;
    transition: all .2s ease-in-out 0s
}

.login-space .group label .icon:before {
    left: 3px;
    width: 5px;
    bottom: 6px;
    transform: scale(0) rotate(0)
}

.login-space .group label .icon:after {
    top: 6px;
    right: 0;
    transform: scale(0) rotate(0)
}

.login-space .group .check:checked+label {
    color: #fff
}

.login-space .group .check:checked+label .icon {
    background: #1161ee
}

.login-space .group .check:checked+label .icon:before {
    transform: scale(1) rotate(45deg)
}

.login-space .group .check:checked+label .icon:after {
    transform: scale(1) rotate(-45deg)
}

.login-snip .sign-in:checked+.tab+.sign-up+.tab+.login-space .login {
    transform: rotate(0)
}

.login-snip .sign-up:checked+.tab+.login-space .sign-up-form {
    transform: rotate(0)
}

*,
:after,
:before {
    box-sizing: border-box
}

.clearfix:after,
.clearfix:before {
    content: '';
    display: table
}

.clearfix:after {
    clear: both;
    display: block
}

a {
    color: inherit;
    text-decoration: none
}

.hr {
    height: 2px;
    margin: 60px 0 50px 0;
    background: rgba(255, 255, 255, .2)
}

.foot {
    text-align: center
}

.card {
    width: 500px;
    left: 100px
}

::placeholder {
    color: #b3b3b3
}
</style>
<br />
<br />
<body>
    <div class="loader" style="display:none">
    </div>
        <div class="row">
            <div class="col-md-6 mx-auto p-0">
                <div class="card">

                    <div class="login-box">
                        @*<h2 style="color:#1161ee" class="text-center">نظام حاضر</h2>*@
                        <div class="login-snip" dir="rtl">

                            <input id="tab-1" type="radio" name="tab" class="sign-in" checked><label for="tab-1" class="tab">تسجيل دخول</label> <input id="tab-2" type="radio" name="tab" class="sign-up"><label for="tab-2" class="tab">مستخدم جديد</label>
                            <div class="login-space">
                                @using (Html.BeginForm("Login", "Account", FormMethod.Post, new { @class = "form-horizontal", role = "form" }))
                            {  @Html.AntiForgeryToken()
                                    <div class="login">
                                        <div class="group"> <label for="user" class="pull-right"> اسم المسخدم </label> <input name="UserName" type="text" class="input" placeholder="ادخل اسم المسخدم" required> </div>
                                        <div class="group"> <label for="pass" class="pull-right">كلمة المرور</label> <input name="Password" type="password" class="input" data-type="password" placeholder="ادخل كلمة المرور" required> </div>
                                        @*<div class="group"> <input id="check" type="checkbox" class="check" checked> <label for="check"><span class="icon"></span> الاحتفاض</label> </div>*@
                                        <div class="group"> <input type="submit" class="button" onclick="Start_Loader()" value="تسجيل دخول"> </div>
                                        <div class="hr"></div>


                                    </div>
                            }
                                @using (Html.BeginForm("Register", "Account", FormMethod.Post, new { @class = "form-horizontal", role = "form" }))
                            {  @Html.AntiForgeryToken()
                                    <div class="sign-up-form">
                                        <div class="group"> <label for="user" class="pull-right">اسم المسخدم</label> <input name="UserName" type="text" class="input" placeholder="اسم المستخدم" required> </div>
                                        <div class="group"> <label for="pass" class="pull-right">كلمة المرور</label> <input name="Password" type="password" class="input" data-type="password" placeholder="كلمة المرور" required> </div>
                                        <div class="group"> <label for="pass" class="pull-right">اعادة كلمة المرور</label> <input name="ConfirmPassword" type="password" class="input" data-type="password" required placeholder="اعادة كلمة المرور"> </div>
                                        <div class="group"> <label for="pass" class="pull-right">الرقم الوظيفي</label> <input name="Employee_Number" type="text" class="input" placeholder="الرقم الوظيفي" required> </div>
                                        <div class="group"> <input type="submit" class="button" onclick="Start_Loader()" value="تسجيل"> </div>
                                        <div class="hr"></div>
                                        <div class="foot"> <label for="tab-1">يوجد حساب</label> </div>
                                    </div>
                            }
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
   
</body>

    <script src="~/assets/plugins/jquery/jquery.min.js"></script>

    <!-- Bootstrap Bundle js -->
    <script src="~/assets/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <!-- Ionicons js -->
    <script src="~/assets/plugins/ionicons/ionicons.js"></script>

    <!-- Eva-Icons js -->
    <script src="~/assets/plugins/web-fonts/eva.min.js"></script>

    <!-- Moment js -->
    <script src="~/assets/plugins/moment/moment.js"></script>

    <!-- Perfect-scrollbar js -->
    <script src="~/assets/plugins/perfect-scrollbar/perfect-scrollbar.min.js"></script>

    <!-- Custom Scroll bar Js-->
    <script src="~/assets/plugins/mscrollbar/jquery.mCustomScrollbar.concat.min.js"></script>

    <!-- Custom js -->
    <script src="~/assets/js/custom.js"></script>

    @*<h2>@ViewBag.Title.</h2>
        <div class="row">
            <div class="col-md-8">
                <section id="loginForm">
                    @using (Html.BeginForm("Login", "Account", new { ReturnUrl = ViewBag.ReturnUrl }, FormMethod.Post, new { @class = "form-horizontal", role = "form" }))
                    {
                        @Html.AntiForgeryToken()
                        <h4>Use a local account to log in.</h4>
                        <hr />
                        @Html.ValidationSummary(true, "", new { @class = "text-danger" })
                        <div class="form-group">
                            @Html.LabelFor(m => m.Email, new { @class = "col-md-2 control-label" })
                            <div class="col-md-10">
                                @Html.TextBoxFor(m => m.Email, new { @class = "form-control" })
                                @Html.ValidationMessageFor(m => m.Email, "", new { @class = "text-danger" })
                            </div>
                        </div>
                        <div class="form-group">
                            @Html.LabelFor(m => m.Password, new { @class = "col-md-2 control-label" })
                            <div class="col-md-10">
                                @Html.PasswordFor(m => m.Password, new { @class = "form-control" })
                                @Html.ValidationMessageFor(m => m.Password, "", new { @class = "text-danger" })
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-md-offset-2 col-md-10">
                                <div class="checkbox">
                                    @Html.CheckBoxFor(m => m.RememberMe)
                                    @Html.LabelFor(m => m.RememberMe)
                                </div>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-md-offset-2 col-md-10">
                                <input type="submit" value="Log in" class="btn btn-default" />
                            </div>
                        </div>
                        <p>
                            @Html.ActionLink("Register as a new user", "Register")
                        </p>
                        @* Enable this once you have account confirmation enabled for password reset functionality
                            <p>
                                @Html.ActionLink("Forgot your password?", "ForgotPassword")
                            </p>*@
    @*}
                </section>
            </div>
            <div class="col-md-4">
                <section id="socialLoginForm">
                    @Html.Partial("_ExternalLoginsListPartial", new ExternalLoginListViewModel { ReturnUrl = ViewBag.ReturnUrl })
                </section>
            </div>
        </div>*@

    @*@section Scripts {
            @Scripts.Render("~/bundles/jqueryval")
        }*@
